using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Planner.Data;
using System.Security.Claims;

namespace Planner.Features;

public enum DocumentScope { Client, Project, Task }
public enum DocumentView { All, Notes, Attachments, Hidden }

internal sealed record DocumentNote(int Id, string? Description, DateTime? CreatedAt, bool CanDelete);
internal sealed record DocumentAttachment(int Id, string? FileName, string? Location,
    int? TypeId, string? TypeLabel, string? Description, bool CanChange);
internal sealed record DocumentList(bool CanAdd, List<DocumentNote> Notes, List<DocumentAttachment> Attachments,
    List<Choice> AttachmentTypes);

internal sealed class WorkspaceDocuments(
    IDbContextFactory<PlannerDbContext> contextFactory,
    AuthenticationStateProvider authentication,
    IWebHostEnvironment hosting,
    TimeProvider clock,
    IConfiguration configuration)
{
    private readonly string _directoryPath = Path.GetFullPath(
        configuration["Planner:AttachmentsPath"] ?? Path.Combine("App_Data", "attachments"), hosting.ContentRootPath);

    public async Task<DocumentList?> GetAsync(DocumentScope scope, int ownerId)
    {
        var userId = await UserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var access = await AccessAsync(db, scope, ownerId, userId);
        if (!access.CanRead) return null;

        var notes = scope switch
        {
            DocumentScope.Client => db.ClientNotes.Where(row => row.IdClient == ownerId && row.IsActive == 1)
                .OrderByDescending(row => row.CreatedAt).ThenByDescending(row => row.Id)
                .Select(row => new DocumentNote(row.Id, row.Description, row.CreatedAt, row.CreatedBy == userId)),
            DocumentScope.Project => db.ProjectNotes.Where(row => row.IdProject == ownerId && row.IsActive == 1)
                .OrderByDescending(row => row.CreatedAt).ThenByDescending(row => row.Id)
                .Select(row => new DocumentNote(row.Id, row.Description, row.CreatedAt, row.CreatedBy == userId)),
            DocumentScope.Task => db.TaskNotes.Where(row => row.IdTask == ownerId && row.IsActive == 1)
                .OrderByDescending(row => row.CreatedAt).ThenByDescending(row => row.Id)
                .Select(row => new DocumentNote(row.Id, row.Description, row.CreatedAt, row.CreatedBy == userId)),
            _ => throw new ArgumentOutOfRangeException(nameof(scope))
        };

        var types = access.CanAdd
            ? await db.AttachmentTypes.Where(row => row.IsActive == 1 && row.Definition != null)
                .OrderBy(row => row.Definition).ThenBy(row => row.Id)
                .Select(row => new Choice(row.Id, row.Definition!)).ToListAsync()
            : [];
        return new(access.CanAdd, await notes.ToListAsync(), await Attachments(db, scope, ownerId, userId).ToListAsync(),
            types);
    }

    public async Task AddNoteAsync(DocumentScope scope, int ownerId, string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new WorkspaceException("Introdu textul notiței.");

        var text = description.Trim();
        var userId = await UserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        await RequireWriteAsync(db, scope, ownerId, userId);

        switch (scope)
        {
            case DocumentScope.Client:
                db.ClientNotes.Add(new ClientNote
                {
                    IdClient = ownerId, Description = text, IsActive = 1,
                    CreatedAt = now, ModifiedAt = now, CreatedBy = userId, ModifiedBy = userId
                });
                break;
            case DocumentScope.Project:
                db.ProjectNotes.Add(new ProjectNote
                {
                    IdProject = ownerId, Description = text, IsActive = 1,
                    CreatedAt = now, ModifiedAt = now, CreatedBy = userId, ModifiedBy = userId
                });
                break;
            case DocumentScope.Task:
                db.TaskNotes.Add(new TaskNote
                {
                    IdTask = ownerId, Description = text, IsActive = 1,
                    CreatedAt = now, ModifiedAt = now, CreatedBy = userId, ModifiedBy = userId
                });
                break;
        }
        await db.SaveChangesAsync();
    }

    public async Task AddAttachmentAsync(
        DocumentScope scope, int ownerId, Stream contents, string name, string? contentType, int? typeId, string? description)
    {
        var userId = await UserIdAsync();
        var fileName = Path.GetFileName(name.Replace('\\', '/'));
        if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 200)
            throw new WorkspaceException("Alege un fișier cu un nume de cel mult 200 de caractere.");

        if (contentType?.Length > 200) contentType = null;
        await using var db = await contextFactory.CreateDbContextAsync();
        await RequireWriteAsync(db, scope, ownerId, userId);
        await ValidateTypeAsync(db, typeId);
        var text = CleanDescription(description);

        var location = Guid.NewGuid().ToString("N");
        var path = Path.Combine(_directoryPath, location);
        Directory.CreateDirectory(_directoryPath);
        var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, true);
        try
        {
            await using (file)
            {
                await contents.CopyToAsync(file);
            }
        }
        catch
        {
            File.Delete(path);
            throw;
        }

        var now = clock.GetLocalNow().DateTime;
        switch (scope)
        {
            case DocumentScope.Client:
                db.ClientAttachments.Add(new ClientAttachment
                {
                    IdClient = ownerId, Filename = fileName, FileType = contentType, FileLocation = location, IsActive = 1,
                    IdZAttachmentType = typeId, Description = text,
                    CreatedAt = now, ModifiedAt = now, CreatedBy = userId, ModifiedBy = userId
                });
                break;
            case DocumentScope.Project:
                db.ProjectAttachments.Add(new ProjectAttachment
                {
                    IdProject = ownerId, Filename = fileName, FileType = contentType, FileLocation = location, IsActive = 1,
                    IdZAttachmentType = typeId, Description = text,
                    CreatedAt = now, ModifiedAt = now, CreatedBy = userId, ModifiedBy = userId
                });
                break;
            case DocumentScope.Task:
                db.TaskAttachments.Add(new TaskAttachment
                {
                    IdTask = ownerId, Filename = fileName, FileType = contentType, FileLocation = location, IsActive = 1,
                    IdZAttachmentType = typeId, Description = text,
                    CreatedAt = now, ModifiedAt = now, CreatedBy = userId, ModifiedBy = userId
                });
                break;
        }
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is Npgsql.PostgresException)
        {
            File.Delete(path);
            throw;
        }
    }

    public async Task DeleteNoteAsync(DocumentScope scope, int ownerId, int documentId)
    {
        var userId = await UserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        await RequireWriteAsync(db, scope, ownerId, userId);
        var updated = scope switch
        {
            DocumentScope.Client => await db.ClientNotes.Where(row =>
                row.Id == documentId && row.IdClient == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsActive, 0)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            DocumentScope.Project => await db.ProjectNotes.Where(row =>
                row.Id == documentId && row.IdProject == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsActive, 0)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            DocumentScope.Task => await db.TaskNotes.Where(row =>
                row.Id == documentId && row.IdTask == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsActive, 0)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            _ => throw new ArgumentOutOfRangeException(nameof(scope))
        };
        PlannerWorkspace.EnsureAffected(updated, "Notița nu este disponibilă pentru ștergere.");
    }

    public async Task DeleteAttachmentAsync(DocumentScope scope, int ownerId, int documentId)
    {
        var userId = await UserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        await RequireWriteAsync(db, scope, ownerId, userId);
        var updated = scope switch
        {
            DocumentScope.Client => await db.ClientAttachments.Where(row =>
                row.Id == documentId && row.IdClient == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsActive, 0)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            DocumentScope.Project => await db.ProjectAttachments.Where(row =>
                row.Id == documentId && row.IdProject == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsActive, 0)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            DocumentScope.Task => await db.TaskAttachments.Where(row =>
                row.Id == documentId && row.IdTask == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsActive, 0)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            _ => throw new ArgumentOutOfRangeException(nameof(scope))
        };
        PlannerWorkspace.EnsureAffected(updated, "Atașamentul nu este disponibil pentru ștergere.");
    }

    public async Task UpdateAttachmentAsync(
        DocumentScope scope, int ownerId, int documentId, int? typeId, string? description)
    {
        var userId = await UserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        await RequireWriteAsync(db, scope, ownerId, userId);
        var current = await Attachments(db, scope, ownerId, userId, documentId).SingleOrDefaultAsync();
        if (current?.CanChange != true)
            throw new WorkspaceException("Atașamentul nu este disponibil pentru editare.");

        if (current.TypeId != typeId) await ValidateTypeAsync(db, typeId);
        var text = CleanDescription(description);
        var updated = scope switch
        {
            DocumentScope.Client => await db.ClientAttachments.Where(row =>
                row.Id == documentId && row.IdClient == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IdZAttachmentType, typeId).SetProperty(row => row.Description, text)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            DocumentScope.Project => await db.ProjectAttachments.Where(row =>
                row.Id == documentId && row.IdProject == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IdZAttachmentType, typeId).SetProperty(row => row.Description, text)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            DocumentScope.Task => await db.TaskAttachments.Where(row =>
                row.Id == documentId && row.IdTask == ownerId && row.IsActive == 1 && row.CreatedBy == userId)
                .ExecuteUpdateAsync(update => update.SetProperty(row => row.IdZAttachmentType, typeId).SetProperty(row => row.Description, text)
                    .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now)),
            _ => throw new ArgumentOutOfRangeException(nameof(scope))
        };
        PlannerWorkspace.EnsureAffected(updated, "Atașamentul nu este disponibil pentru editare.");
    }

    public async Task<IResult> DownloadAsync(
        ClaimsPrincipal principal, DocumentScope scope, int ownerId, int attachmentId)
    {
        var userId = PlannerWorkspace.GetUserId(principal);
        await using var db = await contextFactory.CreateDbContextAsync();
        if (!(await AccessAsync(db, scope, ownerId, userId)).CanRead) return Results.NotFound();

        var file = await Attachments(db, scope, ownerId, userId, attachmentId).SingleOrDefaultAsync();
        if (file is null || !Guid.TryParseExact(file.Location, "N", out var location)) return Results.NotFound();

        var path = Path.Combine(_directoryPath, location.ToString("N"));
        return File.Exists(path)
            ? Results.File(path, "application/octet-stream", fileDownloadName: file.FileName ?? "atasament")
            : Results.NotFound();
    }

    private async Task<int> UserIdAsync() =>
        PlannerWorkspace.GetUserId((await authentication.GetAuthenticationStateAsync()).User);

    private static async Task ValidateTypeAsync(PlannerDbContext db, int? typeId)
    {
        if (typeId.HasValue && !await db.AttachmentTypes.AnyAsync(type => type.Id == typeId && type.IsActive == 1))
            throw new WorkspaceException("Alege un tip de atașament disponibil.");
    }

    private static string? CleanDescription(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static async Task RequireWriteAsync(PlannerDbContext db, DocumentScope scope, int ownerId, int userId)
    {
        if (!(await AccessAsync(db, scope, ownerId, userId)).CanAdd)
            throw new WorkspaceException("Nu ai acces la modificarea acestor documente.");
    }

    private static async Task<(bool CanRead, bool CanAdd)> AccessAsync(
        PlannerDbContext db, DocumentScope scope, int ownerId, int userId)
    {
        switch (scope)
        {
            case DocumentScope.Client:
                var ownsClient = await db.Clients.AnyAsync(client =>
                    client.Id == ownerId && client.IsActive == 1 && client.CreatedBy == userId);
                return (ownsClient, ownsClient);
            case DocumentScope.Project:
                var member = await PlannerWorkspace.ProjectsFor(db, userId).AnyAsync(project => project.Id == ownerId);
                return (member, member);
            case DocumentScope.Task:
                var task = await PlannerWorkspace.TasksFor(db, userId).Where(task => task.Id == ownerId)
                    .Select(task => new { task.CreatedBy }).SingleOrDefaultAsync();
                return (task is not null, task?.CreatedBy == userId);
            default:
                return (false, false);
        }
    }

    private static IQueryable<DocumentAttachment> Attachments(
        PlannerDbContext db, DocumentScope scope, int ownerId, int userId, int? attachmentId = null) =>
        scope switch
        {
            DocumentScope.Client => db.ClientAttachments.Where(row => row.IdClient == ownerId && row.IsActive == 1 &&
                (attachmentId == null || row.Id == attachmentId)).OrderByDescending(row => row.Id)
                .Select(row => new DocumentAttachment(row.Id, row.Filename, row.FileLocation, row.IdZAttachmentType,
                    db.AttachmentTypes.Where(type => type.Id == row.IdZAttachmentType).Select(type => type.Definition).FirstOrDefault(),
                    row.Description, row.CreatedBy == userId)),
            DocumentScope.Project => db.ProjectAttachments.Where(row => row.IdProject == ownerId && row.IsActive == 1 &&
                (attachmentId == null || row.Id == attachmentId)).OrderByDescending(row => row.Id)
                .Select(row => new DocumentAttachment(row.Id, row.Filename, row.FileLocation, row.IdZAttachmentType,
                    db.AttachmentTypes.Where(type => type.Id == row.IdZAttachmentType).Select(type => type.Definition).FirstOrDefault(),
                    row.Description, row.CreatedBy == userId)),
            DocumentScope.Task => db.TaskAttachments.Where(row => row.IdTask == ownerId && row.IsActive == 1 &&
                (attachmentId == null || row.Id == attachmentId)).OrderByDescending(row => row.Id)
                .Select(row => new DocumentAttachment(row.Id, row.Filename, row.FileLocation, row.IdZAttachmentType,
                    db.AttachmentTypes.Where(type => type.Id == row.IdZAttachmentType).Select(type => type.Definition).FirstOrDefault(),
                    row.Description, row.CreatedBy == userId)),
            _ => throw new ArgumentOutOfRangeException(nameof(scope))
        };
}

internal static class AttachmentDownloads
{
    public static void MapAttachmentDownloads(this WebApplication app)
    {
        app.MapGet("/atasamente/{scope}/{ownerId:int}/{attachmentId:int}",
            (DocumentScope scope, int ownerId, int attachmentId, HttpContext context, WorkspaceDocuments documents) =>
                documents.DownloadAsync(context.User, scope, ownerId, attachmentId))
            .RequireAuthorization();
    }
}
