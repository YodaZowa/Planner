using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Planner.Data;

namespace Planner.Features;

internal sealed class MeetingForm : IValidatableObject
{
    [Required(ErrorMessage = "Introdu titlul întâlnirii.")]
    [StringLength(200, ErrorMessage = "Titlul poate avea cel mult 200 de caractere.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Alege clientul.")]
    public int? ClientId { get; set; }

    public int? ProjectId { get; set; }
    public int? TypeId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Participants { get; set; }
    public string? Purpose { get; set; }
    public string? Conclusions { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
        {
            yield return new ValidationResult("Data de sfârșit trebuie să fie în aceeași zi sau după data de început.",
                [nameof(EndDate)]);
        }
    }
}

internal sealed record MeetingClientChoice(int Id, string Label, bool CanCreateGeneral);
internal sealed record MeetingProjectChoice(int Id, int ClientId, string Label);
internal sealed record MeetingChoices(
    List<MeetingClientChoice> Clients, List<MeetingProjectChoice> Projects, List<Choice> Types);
internal sealed record MeetingRow(
    int Id, uint Version, string? Title, int? ClientId, int? ProjectId, string? ProjectName,
    int? TypeId, string? TypeLabel, DateOnly? StartDate, DateOnly? EndDate, string? Participants, string? Purpose,
    string? Conclusions, bool CanEdit);

internal sealed record DashboardMeeting(
    int Id, string? Title, int? ClientId, string? ClientName, int? ProjectId, string? ProjectName,
    DateOnly FirstDay, DateOnly LastDay);

internal sealed class WorkspaceMeetings(
    IDbContextFactory<PlannerDbContext> contextFactory,
    AuthenticationStateProvider authentication,
    TimeProvider clock)
{
    public async Task<MeetingChoices> GetChoicesAsync()
    {
        var userId = await UserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var clients = await PlannerWorkspace.ClientsFor(db, userId)
            .OrderBy(row => row.Name).ThenBy(row => row.Id)
            .Select(row => new MeetingClientChoice(row.Id, row.Name ?? "Client fără nume", row.CreatedBy == userId))
            .ToListAsync();
        var projects = await PlannerWorkspace.ProjectsFor(db, userId)
            .OrderBy(row => row.Name).ThenBy(row => row.Id)
            .Select(row => new MeetingProjectChoice(row.Id, row.IdClient!.Value, row.Name ?? "Proiect fără nume"))
            .ToListAsync();
        var types = await db.MeetingTypes.Where(row => row.IsActive == 1 && row.Definition != null)
            .OrderBy(row => row.Definition).ThenBy(row => row.Id)
            .Select(row => new Choice(row.Id, row.Definition!)).ToListAsync();
        return new(clients, projects, types);
    }

    public async Task<List<MeetingRow>> GetAsync(int clientId, int? projectId)
    {
        var userId = await UserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        return await (
            from meeting in AvailableMeetings(db, userId)
            join linkedProject in db.Projects on meeting.IdProject equals (int?)linkedProject.Id into linkedProjects
            from project in linkedProjects.DefaultIfEmpty()
            let meetingClient = project == null ? meeting.IdClient : project.IdClient
            where meetingClient == clientId &&
                (!projectId.HasValue || meeting.IdProject == projectId)
            orderby meeting.StartDate == null, meeting.StartDate descending, meeting.Id descending
            select new MeetingRow(meeting.Id, meeting.Version, meeting.Title, meetingClient,
                meeting.IdProject, project == null ? null : project.Name, meeting.IdZMeetingType,
                db.MeetingTypes.Where(row => row.Id == meeting.IdZMeetingType)
                    .Select(row => row.Definition).FirstOrDefault(),
                meeting.StartDate, meeting.EndDate, meeting.Participants, meeting.Purpose,
                meeting.Conclusions, meeting.CreatedBy == userId)).ToListAsync();
    }

    public async Task<List<DashboardMeeting>> GetPeriodAsync(DateOnly start, DateOnly end)
    {
        var userId = await UserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        return await (
            from meeting in AvailableMeetings(db, userId)
            let firstDay = meeting.StartDate ?? meeting.EndDate
            let lastDay = meeting.EndDate ?? meeting.StartDate
            where firstDay <= end && lastDay >= start
            join linkedProject in db.Projects on meeting.IdProject equals (int?)linkedProject.Id into linkedProjects
            from project in linkedProjects.DefaultIfEmpty()
            let clientId = project == null ? meeting.IdClient : project.IdClient
            join linkedClient in db.Clients on clientId equals (int?)linkedClient.Id into linkedClients
            from client in linkedClients.DefaultIfEmpty()
            orderby firstDay, meeting.Id
            select new DashboardMeeting(meeting.Id, meeting.Title, clientId, client == null ? null : client.Name,
                meeting.IdProject, project == null ? null : project.Name, firstDay!.Value, lastDay!.Value))
            .ToListAsync();
    }

    public async Task SaveAsync(MeetingForm form, int? meetingId, uint? version)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(form, new ValidationContext(form), errors, validateAllProperties: true))
            throw new WorkspaceException(errors[0].ErrorMessage ?? "Verifică datele întâlnirii.");

        var userId = await UserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var meeting = new Meeting { CreatedBy = userId, IsActive = 1 };
        if (meetingId.HasValue)
        {
            meeting = await AvailableMeetings(db, userId)
                .SingleOrDefaultAsync(row => row.Id == meetingId && row.CreatedBy == userId)
                ?? throw new WorkspaceException("Întâlnirea nu este disponibilă pentru editare.");
            if (meeting.Version != version)
                throw new WorkspaceException("Întâlnirea a fost modificată între timp. Redeschide formularul.");
        }

        await ValidateContextAsync(db, userId, form);
        if (form.TypeId.HasValue && form.TypeId != meeting.IdZMeetingType &&
            !await db.MeetingTypes.AnyAsync(row => row.Id == form.TypeId && row.IsActive == 1))
            throw new WorkspaceException("Alege un tip de întâlnire disponibil.");

        var now = clock.GetLocalNow().DateTime;
        meeting.IdClient = form.ClientId;
        meeting.IdProject = form.ProjectId;
        meeting.Title = form.Title.Trim();
        meeting.IdZMeetingType = form.TypeId;
        meeting.StartDate = form.StartDate;
        meeting.EndDate = form.EndDate;
        meeting.Participants = Clean(form.Participants);
        meeting.Purpose = Clean(form.Purpose);
        meeting.Conclusions = Clean(form.Conclusions);
        meeting.ModifiedBy = userId;
        meeting.ModifiedAt = now;
        if (!meetingId.HasValue)
        {
            meeting.CreatedAt = now;
            db.Meetings.Add(meeting);
        }
        await PlannerWorkspace.SaveEditAsync(db);
    }

    public async Task DeleteAsync(int meetingId, uint version)
    {
        var userId = await UserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        var affected = await AvailableMeetings(db, userId)
            .Where(row => row.Id == meetingId && row.CreatedBy == userId && row.Version == version)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.IsActive, 0)
                .SetProperty(row => row.ModifiedBy, userId).SetProperty(row => row.ModifiedAt, now));
        PlannerWorkspace.EnsureAffected(affected, "Întâlnirea s-a modificat sau nu este disponibilă pentru ștergere.");
    }

    private async Task<int> UserIdAsync() =>
        PlannerWorkspace.GetUserId((await authentication.GetAuthenticationStateAsync()).User);

    private static IQueryable<Meeting> AvailableMeetings(PlannerDbContext db, int userId)
    {
        var projects = PlannerWorkspace.ProjectsFor(db, userId);
        var ownedClients = db.Clients.Where(row => row.IsActive == 1 && row.CreatedBy == userId);
        return db.Meetings.Where(row => row.IsActive == 1 &&
            (row.IdProject.HasValue
                ? projects.Any(project => project.Id == row.IdProject)
                : row.IdClient.HasValue
                    ? ownedClients.Any(client => client.Id == row.IdClient)
                    : row.CreatedBy == userId));
    }

    private static async Task ValidateContextAsync(PlannerDbContext db, int userId, MeetingForm form)
    {
        if (form.ProjectId.HasValue)
        {
            if (!await PlannerWorkspace.ProjectsFor(db, userId)
                .AnyAsync(row => row.Id == form.ProjectId && row.IdClient == form.ClientId))
                throw new WorkspaceException("Alege un proiect disponibil al clientului selectat.");
        }
        else if (!await db.Clients.AnyAsync(row =>
            row.Id == form.ClientId && row.IsActive == 1 && row.CreatedBy == userId))
        {
            throw new WorkspaceException("Pentru acest client, alege un proiect la care ai acces.");
        }
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
