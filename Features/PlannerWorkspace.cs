using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Planner.Data;

namespace Planner.Features;

internal sealed class PlannerWorkspace(
    IDbContextFactory<PlannerDbContext> contextFactory,
    AuthenticationStateProvider authentication,
    TimeProvider clock)
{
    public const string NotStarted = "Neînceput";
    public const string ClientDeployTitle = "Deploy mediu client";
    private const string InProgress = "În lucru";
    private const string Completed = "Finalizat";
    private const string Abandoned = "Renunțat";
    private const string Development = "Dezvoltare";
    private const string Bug = "Bug";
    private const string Urgent = "Urgent";

    public static bool CanRecordDeployment(string? category) => category is Development or Bug;

    public async Task<List<ClientRow>> GetClientsAsync()
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        return await ClientsFor(db, userId)
            .OrderBy(client => client.Name).ThenBy(client => client.Id)
            .Select(client => new ClientRow(client.Id, client.Name, client.Description))
            .ToListAsync();
    }

    public async Task<ClientPageData?> GetClientAsync(int clientId)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var client = await ClientsFor(db, userId).SingleOrDefaultAsync(row => row.Id == clientId);
        if (client is null)
        {
            return null;
        }

        var projects = await ProjectsFor(db, userId)
            .Where(project => project.IdClient == clientId)
            .OrderBy(project => project.Name).ThenBy(project => project.Id)
            .Select(project => new ProjectRow(
                project.Id, project.Name, project.Description,
                db.ProjectStatuses.Where(status => status.Id == project.IdZProjectStatus)
                    .Select(status => status.Definition).FirstOrDefault(),
                project.StartDate, project.EndDate))
            .ToListAsync();

        return new(new ClientRow(client.Id, client.Name, client.Description), client.CreatedBy == userId, projects);
    }

    public async Task<int> CreateClientAsync(ClientForm form)
    {
        Validate(form);
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();

        var client = new Client
        {
            Name = form.Name.Trim(),
            Description = Clean(form.Description),
            IsActive = 1,
            CreatedBy = userId,
            ModifiedBy = userId,
            CreatedAt = now,
            ModifiedAt = now
        };
        db.Clients.Add(client);
        await db.SaveChangesAsync();
        return client.Id;
    }

    public async Task DeleteClientAsync(int clientId)
    {
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        var updated = await db.Clients.Where(client => client.Id == clientId && client.IsActive == 1 &&
                client.CreatedBy == userId)
            .ExecuteUpdateAsync(update => update.SetProperty(client => client.IsActive, 0)
                .SetProperty(client => client.ModifiedBy, userId).SetProperty(client => client.ModifiedAt, now));
        EnsureAffected(updated, "Clientul nu este disponibil pentru ștergere.");
    }

    public async Task<int> CreateProjectAsync(int clientId, ProjectForm form)
    {
        Validate(form);
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (!await db.Clients.AnyAsync(client =>
            client.Id == clientId && client.IsActive == 1 && client.CreatedBy == userId))
        {
            throw new WorkspaceException("Poți crea proiecte pentru clienții adăugați de tine.");
        }

        var project = new Project
        {
            IdClient = clientId,
            IsActive = 1,
            CreatedBy = userId,
            CreatedAt = now
        };
        ApplyProject(project, form, userId, now);
        project.IdZProjectStatus = null;
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        db.ProjectMembers.Add(new ProjectMember
        {
            IdProject = project.Id,
            IdUser = userId,
            IsActive = 1,
            CreatedBy = userId,
            ModifiedBy = userId,
            CreatedAt = now,
            ModifiedAt = now
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return project.Id;
    }

    public async Task<ProjectPageData?> GetProjectAsync(int projectId)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var project = await ProjectsFor(db, userId).AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == projectId);
        if (project is null)
        {
            return null;
        }

        var clientName = await db.Clients.Where(client => client.Id == project.IdClient)
            .Select(client => client.Name).SingleOrDefaultAsync();
        var status = await db.ProjectStatuses.Where(row => row.Id == project.IdZProjectStatus)
            .Select(row => row.Definition).SingleOrDefaultAsync();
        var statuses = await db.ProjectStatuses.Where(row => row.IsActive == 1 && row.Definition != null)
            .OrderBy(row => row.Id).Select(row => new Choice(row.Id, row.Definition!)).ToListAsync();
        return new(project, clientName, status, project.CreatedBy == userId, statuses);
    }

    public async Task<TaskListPage> GetProjectTasksAsync(int projectId, TaskFilters filters, int page)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var tasks = TasksFor(db, userId).Where(task => task.IdProject == projectId);
        return await GetTaskListPageAsync(db, tasks, userId, filters, page);
    }

    public async Task<List<ProjectListRow>> GetProjectsAsync()
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        return await (
            from project in ProjectsFor(db, userId)
            join client in db.Clients on project.IdClient equals (int?)client.Id
            orderby project.Name, client.Name, project.Id
            select new ProjectListRow(project.Id, project.Name, client.Name, project.Description,
                db.ProjectStatuses.Where(status => status.Id == project.IdZProjectStatus)
                    .Select(status => status.Definition).FirstOrDefault())).ToListAsync();
    }

    public async Task UpdateProjectAsync(int projectId, DateTime? expectedModifiedAt, ProjectForm form)
    {
        Validate(form);
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var project = await ProjectsFor(db, userId)
            .SingleOrDefaultAsync(row => row.Id == projectId && row.CreatedBy == userId)
            ?? throw new WorkspaceException("Proiectul nu este disponibil pentru editare.");

        CheckVersion(project.ModifiedAt, expectedModifiedAt);
        if (form.StatusId != project.IdZProjectStatus && form.StatusId.HasValue &&
            !await db.ProjectStatuses.AnyAsync(row => row.Id == form.StatusId && row.IsActive == 1))
        {
            throw new WorkspaceException("Alege un status de proiect disponibil.");
        }

        ApplyProject(project, form, userId, clock.GetLocalNow().DateTime);
        await SaveEditAsync(db);
    }

    public async Task DeactivateProjectAsync(int projectId, DateTime? expectedModifiedAt)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var project = await ProjectsFor(db, userId)
            .SingleOrDefaultAsync(row => row.Id == projectId && row.CreatedBy == userId)
            ?? throw new WorkspaceException("Proiectul nu este disponibil pentru dezactivare.");
        CheckVersion(project.ModifiedAt, expectedModifiedAt);
        project.IsActive = 0;
        project.ModifiedBy = userId;
        project.ModifiedAt = clock.GetLocalNow().DateTime;
        await SaveEditAsync(db);
    }

    public async Task<DashboardOverview> GetDashboardOverviewAsync()
    {
        var userId = await GetUserIdAsync();
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        await using var db = await contextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);

        var tasks = TasksFor(db, userId);
        var projects = await (
            from task in tasks
            join project in db.Projects on task.IdProject equals (int?)project.Id
            join client in db.Clients on project.IdClient equals (int?)client.Id
            group task by new { project.Id, ProjectName = project.Name, ClientName = client.Name } into projectTasks
            select new DashboardProject(projectTasks.Key.Id, projectTasks.Key.ProjectName, projectTasks.Key.ClientName,
                projectTasks.Count(), projectTasks.Count(task => db.TaskStatuses.Any(status =>
                    status.Id == task.IdZTaskStatus && status.Definition == InProgress)))).ToListAsync();

        var open = OpenTasks(db, tasks);
        var urgent = UrgentTasks(db, open);
        var urgentCount = await urgent.CountAsync();
        var overdueCount = await open.CountAsync(task => task.DueDate < today);
        var urgentPreview = await TaskRows(db, OrderByDueDate(urgent).ThenBy(task => task.Id).Take(4), userId)
            .ToListAsync();
        var deadlineEnd = today.AddDays(6);
        var deadlineCounts = await GetDashboardDeadlineCountsAsync(open, today, deadlineEnd);
        await transaction.CommitAsync();

        var deadlines = DashboardDeadline.IncludeEmptyDays(deadlineCounts, today, deadlineEnd);
        var topTotal = projects.OrderByDescending(project => project.Total)
            .ThenBy(project => project.Name).ThenBy(project => project.Id).Take(5).ToList();
        var topInProgress = projects.Where(project => project.InProgress > 0)
            .OrderByDescending(project => project.InProgress)
            .ThenBy(project => project.Name).ThenBy(project => project.Id).Take(5).ToList();

        return new(today, projects.Sum(project => project.Total), projects.Sum(project => project.InProgress),
            urgentCount, overdueCount, topTotal, topInProgress, deadlines, urgentPreview);
    }

    public async Task<TaskListPage> GetDashboardAsync(TaskFilters filters, int page,
        DashboardView view = DashboardView.WeeklyFocus, DateOnly? deadline = null)
    {
        var userId = await GetUserIdAsync();
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var weekStart = GetWeekStart(today);
        var nextWeek = weekStart.AddDays(7);
        var upcomingEnd = today.AddDays(7);
        await using var db = await contextFactory.CreateDbContextAsync();
        var tasks = TasksFor(db, userId);
        var open = OpenTasks(db, tasks);
        var selected = view switch
        {
            DashboardView.All => tasks,
            DashboardView.InProgress => open.Where(task => db.TaskStatuses.Any(status =>
                status.Id == task.IdZTaskStatus && status.Definition == InProgress)),
            DashboardView.Urgent => UrgentTasks(db, open),
            DashboardView.Overdue => open.Where(task => task.DueDate < today),
            DashboardView.Upcoming when deadline.HasValue => open.Where(task => task.DueDate == deadline),
            DashboardView.Upcoming => open.Where(task => task.DueDate >= today && task.DueDate < upcomingEnd),
            _ => open.Where(task => db.TaskStatuses.Any(status =>
                    status.Id == task.IdZTaskStatus && status.Definition == InProgress) ||
                (task.DueDate >= weekStart && task.DueDate < nextWeek))
        };

        return await GetTaskListPageAsync(db, selected, userId, filters, page,
            sortByDueDate: view is DashboardView.Urgent or DashboardView.Overdue or DashboardView.Upcoming);
    }

    public async Task<List<DashboardDeadline>> GetDashboardPeriodDeadlinesAsync(DateOnly start, DateOnly end)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        return await GetDashboardDeadlineCountsAsync(TasksFor(db, userId), start, end);
    }

    public async Task<TaskListPage> GetDashboardPeriodTasksAsync(
        TaskFilters filters, int page, DateOnly start, DateOnly end, DateOnly? deadline)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var tasks = TasksFor(db, userId);
        var selected = deadline is DateOnly day
            ? tasks.Where(task => task.DueDate == day && task.DueDate >= start && task.DueDate <= end)
            : tasks.Where(task => (task.DueDate >= start && task.DueDate <= end) ||
                (task.CompletedAt >= start && task.CompletedAt <= end));

        return await GetTaskListPageAsync(db, selected, userId, filters, page, sortByDueDate: true);
    }

    internal static DateOnly GetWeekStart(DateOnly today) => today.AddDays(-(((int)today.DayOfWeek + 6) % 7));

    private static Task<List<DashboardDeadline>> GetDashboardDeadlineCountsAsync(
        IQueryable<PlannerTask> tasks, DateOnly start, DateOnly end) =>
        tasks.Where(task => task.DueDate >= start && task.DueDate <= end)
            .GroupBy(task => task.DueDate!.Value)
            .OrderBy(day => day.Key)
            .Select(day => new DashboardDeadline(day.Key, day.Count()))
            .ToListAsync();

    public async Task<TaskChoices> GetTaskChoicesAsync(bool includeInactive = false)
    {
        await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var categories = await db.TaskBuckets.Where(row => (includeInactive || row.IsActive == 1) && row.Definition != null)
            .OrderBy(row => row.Id).Select(row => new Choice(row.Id, row.Definition!)).ToListAsync();
        var statuses = await db.TaskStatuses.Where(row => (includeInactive || row.IsActive == 1) && row.Definition != null)
            .OrderBy(row => row.Id).Select(row => new Choice(row.Id, row.Definition!)).ToListAsync();
        var priorities = await db.TaskPriorities.Where(row => (includeInactive || row.IsActive == 1) && row.Definition != null)
            .OrderBy(row => row.Id).Select(row => new Choice(row.Id, row.Definition!)).ToListAsync();
        return new(categories, statuses, priorities);
    }

    public async Task<List<Choice>> GetReportProjectsAsync()
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        return await (
            from project in ProjectsFor(db, userId)
            join client in db.Clients on project.IdClient equals (int?)client.Id
            orderby client.Name, project.Name, project.Id
            select new Choice(project.Id, (client.Name ?? "Client") + " / " + (project.Name ?? "Proiect")))
            .ToListAsync();
    }

    public async Task<List<ReportTotal>> GetReportTotalsAsync(int? projectId, bool completedReport)
    {
        var userId = await GetUserIdAsync();
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        await using var db = await contextFactory.CreateDbContextAsync();
        if (completedReport)
        {
            var completedLate = await ReportTasks(db, userId, projectId, today, ReportMetric.CompletedLate).CountAsync();
            return [new(ReportMetric.CompletedLate, "Finalizate după termen", completedLate)];
        }

        var overdue = await ReportTasks(db, userId, projectId, today, ReportMetric.Overdue).CountAsync();
        var urgent = await ReportTasks(db, userId, projectId, today, ReportMetric.Urgent).CountAsync();
        return [new(ReportMetric.Overdue, "Întârzieri", overdue), new(ReportMetric.Urgent, "Urgențe", urgent)];
    }

    public async Task<TaskListPage> GetReportTasksAsync(int? projectId, ReportMetric metric, TaskFilters filters, int page)
    {
        var userId = await GetUserIdAsync();
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        await using var db = await contextFactory.CreateDbContextAsync();
        var tasks = ReportTasks(db, userId, projectId, today, metric);
        return await GetTaskListPageAsync(db, tasks, userId, filters, page);
    }

    public async Task<List<ChangelogEntry>> GetChangelogAsync(int projectId)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        return await (
            from task in TasksFor(db, userId)
            join item in db.TaskItems on (int?)task.Id equals item.IdTask
            where task.IdProject == projectId && item.IsActive == 1 && item.IsClientDeploy &&
                item.IsCompleted == 1 && item.CompletedAt != null
            orderby item.CompletedAt descending, task.Id
            select new ChangelogEntry(task.Id, task.Title, task.Description, task.RequestedBy, task.RequestedOn,
                task.RequestReason, item.CompletedAt!.Value)).ToListAsync();
    }

    public async Task<TaskPageData?> GetTaskAsync(int taskId)
    {
        var userId = await GetUserIdAsync();
        await using var db = await contextFactory.CreateDbContextAsync();
        var available = TasksFor(db, userId);
        var task = await available.AsNoTracking().SingleOrDefaultAsync(row => row.Id == taskId);
        if (task is null)
        {
            return null;
        }

        var row = await TaskRows(db, available.Where(row => row.Id == taskId), userId).SingleOrDefaultAsync();
        if (row is null)
        {
            return null;
        }

        var checklist = await db.TaskItems.AsNoTracking()
            .Where(item => item.IdTask == taskId && item.IsActive == 1)
            .OrderBy(item => item.SortOrder == null).ThenBy(item => item.SortOrder).ThenBy(item => item.Id)
            .ToListAsync();
        var children = available.Where(child => child.IdParentTask == taskId && child.IdProject == task.IdProject)
            .OrderBy(child => child.DueDate == null).ThenBy(child => child.DueDate).ThenBy(child => child.Id);
        var subtasks = await TaskRows(db, children, userId).ToListAsync();
        return new(task, row, row.CanEdit, checklist, subtasks);
    }

    public async Task<int> CreateTaskAsync(int projectId, int? parentId, TaskForm form)
    {
        Validate(form);
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        if (!await ProjectsFor(db, userId).AnyAsync(project => project.Id == projectId))
        {
            throw new WorkspaceException("Proiectul nu este disponibil.");
        }

        if (parentId.HasValue && !await db.Tasks.AnyAsync(task =>
            task.Id == parentId && task.IdProject == projectId && task.IsActive == 1 &&
            task.IdParentTask == null && task.CreatedBy == userId))
        {
            throw new WorkspaceException("Alege un task principal din proiect.");
        }

        await ValidateTaskChoicesAsync(db, form);
        var category = await db.TaskBuckets.Where(bucket => bucket.Id == form.BucketId)
            .Select(bucket => bucket.Definition).SingleOrDefaultAsync();
        var initialStatus = await db.TaskStatuses.Where(status =>
            status.IsActive == 1 && status.Definition == NotStarted)
            .OrderBy(status => status.Id).Select(status => (int?)status.Id).FirstOrDefaultAsync()
            ?? throw new WorkspaceException("Statusul Neînceput lipsește din nomenclator.");

        var task = new PlannerTask
        {
            IdProject = projectId,
            IdParentTask = parentId,
            IdZTaskStatus = initialStatus,
            IsActive = 1,
            CreatedBy = userId,
            CreatedAt = now
        };
        ApplyTask(task, form, userId, now);

        await using var transaction = await db.Database.BeginTransactionAsync();
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        if (CanRecordDeployment(category))
        {
            var deploy = new ChecklistForm { Title = ClientDeployTitle, IsClientDeploy = true };
            db.TaskItems.Add(CreateChecklistItem(task.Id, deploy, userId, now));
            await db.SaveChangesAsync();
        }
        await transaction.CommitAsync();
        return task.Id;
    }

    public async Task UpdateTaskAsync(int taskId, DateTime? expectedModifiedAt, TaskForm form)
    {
        Validate(form);
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        var task = await TasksFor(db, userId).SingleOrDefaultAsync(row => row.Id == taskId && row.CreatedBy == userId)
            ?? throw new WorkspaceException("Poți edita doar taskurile create de tine.");

        CheckVersion(task.ModifiedAt, expectedModifiedAt);
        await ValidateTaskChoicesAsync(db, form, task);
        if (form.StatusId != task.IdZTaskStatus)
        {
            var status = await db.TaskStatuses.Where(row => row.Id == form.StatusId && row.IsActive == 1)
                .Select(row => row.Definition).SingleOrDefaultAsync()
                ?? throw new WorkspaceException("Alege un status disponibil.");

            task.IdZTaskStatus = form.StatusId;
            task.CompletedAt = status == Completed ? DateOnly.FromDateTime(now) : null;
        }

        ApplyTask(task, form, userId, now);
        await SaveEditAsync(db);
    }

    public async Task DeleteTaskAsync(int taskId)
    {
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        var updated = await TasksFor(db, userId).Where(task => task.Id == taskId && task.CreatedBy == userId)
            .ExecuteUpdateAsync(update => update.SetProperty(task => task.IsActive, 0)
                .SetProperty(task => task.ModifiedBy, userId).SetProperty(task => task.ModifiedAt, now));
        EnsureAffected(updated, "Taskul nu este disponibil pentru ștergere.");
    }

    public async Task AddChecklistItemAsync(int taskId, ChecklistForm form)
    {
        Validate(form);
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        var task = await TasksFor(db, userId).AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == taskId && row.CreatedBy == userId);
        if (task is null)
        {
            throw new WorkspaceException("Poți modifica bifele taskurilor create de tine.");
        }

        if (form.IsClientDeploy)
        {
            var category = await db.TaskBuckets.Where(bucket => bucket.Id == task.IdZBucket)
                .Select(bucket => bucket.Definition).SingleOrDefaultAsync();
            if (!CanRecordDeployment(category))
            {
                throw new WorkspaceException("Bifa de deploy este disponibilă pentru Dezvoltare și Bug.");
            }
        }

        db.TaskItems.Add(CreateChecklistItem(taskId, form, userId, now));
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (form.IsClientDeploy &&
            exception.InnerException is PostgresException { ConstraintName: "task_item_one_client_deploy" })
        {
            throw new WorkspaceException("Acest task are deja o bifă de deploy.");
        }
    }

    public async Task SetChecklistItemAsync(int taskId, int itemId, bool completed)
    {
        var userId = await GetUserIdAsync();
        var timestamp = clock.GetUtcNow();
        var now = TimeZoneInfo.ConvertTime(timestamp, clock.LocalTimeZone).DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        var tasks = TasksFor(db, userId).Where(task => task.CreatedBy == userId);
        var updated = await db.TaskItems.Where(item => item.Id == itemId && item.IdTask == taskId &&
            item.IsActive == 1 && tasks.Any(task => task.Id == item.IdTask &&
                (!completed || !item.IsClientDeploy || item.IsCompleted == 1 ||
                    db.TaskBuckets.Any(bucket => bucket.Id == task.IdZBucket &&
                        (bucket.Definition == Development || bucket.Definition == Bug)))))
            .ExecuteUpdateAsync(update => update
                .SetProperty(item => item.IsCompleted, completed ? 1 : 0)
                .SetProperty(item => item.CompletedAt, item => completed ? item.CompletedAt ?? timestamp : null)
                .SetProperty(item => item.ModifiedBy, userId)
                .SetProperty(item => item.ModifiedAt, now));

        if (updated == 0)
        {
            throw new WorkspaceException("Bifa nu este disponibilă pentru editare.");
        }
    }

    public async Task DeleteChecklistItemAsync(int taskId, int itemId)
    {
        var userId = await GetUserIdAsync();
        var now = clock.GetLocalNow().DateTime;
        await using var db = await contextFactory.CreateDbContextAsync();
        var tasks = TasksFor(db, userId);
        var updated = await db.TaskItems.Where(item => item.Id == itemId && item.IdTask == taskId &&
                item.IsActive == 1 && tasks.Any(task => task.Id == item.IdTask && task.CreatedBy == userId))
            .ExecuteUpdateAsync(update => update.SetProperty(item => item.IsActive, 0)
                .SetProperty(item => item.ModifiedBy, userId).SetProperty(item => item.ModifiedAt, now));
        EnsureAffected(updated, "Bifa nu este disponibilă pentru ștergere.");
    }

    private async Task<int> GetUserIdAsync() =>
        GetUserId((await authentication.GetAuthenticationStateAsync()).User);

    internal static int GetUserId(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated == true &&
            int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), NumberStyles.None,
                CultureInfo.InvariantCulture, out var userId) && userId > 0)
        {
            return userId;
        }

        throw new WorkspaceException("Sesiunea Planner nu este disponibilă. Autentifică-te din nou.");
    }

    internal static IQueryable<Project> ProjectsFor(PlannerDbContext db, int userId) =>
        db.Projects.Where(project => project.IsActive == 1 &&
            db.Clients.Any(client => client.Id == project.IdClient && client.IsActive == 1) &&
            db.ProjectMembers.Any(member =>
                member.IdProject == project.Id && member.IdUser == userId && member.IsActive == 1));

    internal static IQueryable<Client> ClientsFor(PlannerDbContext db, int userId)
    {
        var projects = ProjectsFor(db, userId);
        return db.Clients.Where(client => client.IsActive == 1 &&
            (client.CreatedBy == userId || projects.Any(project => project.IdClient == client.Id)));
    }

    internal static IQueryable<PlannerTask> TasksFor(PlannerDbContext db, int userId)
    {
        var projects = ProjectsFor(db, userId);
        return db.Tasks.Where(task => task.IsActive == 1 && projects.Any(project => project.Id == task.IdProject) &&
            !db.Tasks.Any(parent => parent.Id == task.IdParentTask && parent.IdProject == task.IdProject &&
                parent.IsActive != 1));
    }

    private static IQueryable<PlannerTask> ReportTasks(
        PlannerDbContext db, int userId, int? projectId, DateOnly today, ReportMetric metric)
    {
        var tasks = TasksFor(db, userId);
        if (projectId.HasValue)
        {
            tasks = tasks.Where(task => task.IdProject == projectId);
        }

        if (metric == ReportMetric.CompletedLate)
        {
            return tasks.Where(task => task.CompletedAt > task.DueDate &&
                db.TaskStatuses.Any(status => status.Id == task.IdZTaskStatus && status.Definition == Completed));
        }

        var open = OpenTasks(db, tasks);
        return metric == ReportMetric.Urgent ? UrgentTasks(db, open) : open.Where(task => task.DueDate < today);
    }

    private static IQueryable<PlannerTask> OpenTasks(PlannerDbContext db, IQueryable<PlannerTask> tasks) =>
        tasks.Where(task => !db.TaskStatuses.Any(status =>
            status.Id == task.IdZTaskStatus && (status.Definition == Completed || status.Definition == Abandoned)));

    private static IQueryable<PlannerTask> UrgentTasks(PlannerDbContext db, IQueryable<PlannerTask> tasks) =>
        tasks.Where(task => db.TaskPriorities.Any(priority => priority.Id == task.IdZPriority &&
            priority.Definition == Urgent));

    private static IOrderedQueryable<PlannerTask> OrderByDueDate(IQueryable<PlannerTask> tasks) =>
        tasks.OrderBy(task => task.DueDate == null).ThenBy(task => task.DueDate);

    private static async Task<TaskListPage> GetTaskListPageAsync(
        PlannerDbContext db, IQueryable<PlannerTask> tasks, int userId, TaskFilters filters, int page,
        bool sortByDueDate = false)
    {
        if (filters.StatusId is int statusId)
        {
            tasks = tasks.Where(task => task.IdZTaskStatus == statusId);
        }
        if (filters.CategoryId is int categoryId)
        {
            tasks = tasks.Where(task => task.IdZBucket == categoryId);
        }
        if (filters.PriorityId is int priorityId)
        {
            tasks = tasks.Where(task => task.IdZPriority == priorityId);
        }
        if (filters.DueFrom is DateOnly dueFrom)
        {
            tasks = tasks.Where(task => task.DueDate >= dueFrom);
        }
        if (filters.DueTo is DateOnly dueTo)
        {
            tasks = tasks.Where(task => task.DueDate <= dueTo);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
        var total = await tasks.CountAsync();
        var number = Math.Clamp(page, 1, TaskListPage.CountPages(total));
        var ordered = sortByDueDate ? OrderByDueDate(tasks) : tasks
            .OrderBy(task => task.IdZTaskStatus == null)
            .ThenBy(task => db.TaskStatuses.Any(status => status.Id == task.IdZTaskStatus &&
                (status.Definition == Completed || status.Definition == Abandoned)))
            .ThenBy(task => task.IdZTaskStatus)
            .ThenBy(task => task.DueDate == null)
            .ThenBy(task => task.DueDate);
        ordered = ordered.ThenBy(task => task.IdZPriority == null)
            .ThenByDescending(task => db.TaskPriorities.Any(priority => priority.Id == task.IdZPriority &&
                priority.Definition == Urgent))
            .ThenBy(task => task.IdZPriority)
            .ThenBy(task => task.Id);
        var rows = total == 0 ? [] : await TaskRows(db, ordered, userId)
            .Skip((number - 1) * TaskListPage.Size).Take(TaskListPage.Size).ToListAsync();
        await transaction.CommitAsync();
        return new(rows, number, total);
    }

    private static IQueryable<TaskRow> TaskRows(PlannerDbContext db, IQueryable<PlannerTask> tasks, int userId) =>
        from task in tasks
        join project in db.Projects on task.IdProject equals (int?)project.Id
        join client in db.Clients on project.IdClient equals (int?)client.Id
        select new TaskRow(
            task.Id, project.Id, task.IdParentTask, task.Title,
            db.Tasks.Where(parent => parent.Id == task.IdParentTask && parent.IdProject == task.IdProject &&
                parent.IsActive == 1).Select(parent => parent.Title).FirstOrDefault(),
            client.Name, project.Name,
            db.TaskBuckets.Where(bucket => bucket.Id == task.IdZBucket).Select(bucket => bucket.Definition).FirstOrDefault(),
            db.TaskStatuses.Where(status => status.Id == task.IdZTaskStatus).Select(status => status.Definition).FirstOrDefault(),
            db.TaskPriorities.Where(priority => priority.Id == task.IdZPriority).Select(priority => priority.Definition).FirstOrDefault(),
            task.DueDate, task.CompletedAt, task.CreatedBy == userId);

    private static async Task ValidateTaskChoicesAsync(PlannerDbContext db, TaskForm form, PlannerTask? task = null)
    {
        if ((task is null || form.BucketId != task.IdZBucket) &&
            !await db.TaskBuckets.AnyAsync(bucket => bucket.Id == form.BucketId && bucket.IsActive == 1))
        {
            throw new WorkspaceException("Alege o categorie disponibilă.");
        }

        if (form.PriorityId.HasValue && form.PriorityId != task?.IdZPriority &&
            !await db.TaskPriorities.AnyAsync(priority => priority.Id == form.PriorityId && priority.IsActive == 1))
        {
            throw new WorkspaceException("Alege o prioritate disponibilă.");
        }
    }

    private static void ApplyTask(PlannerTask task, TaskForm form, int userId, DateTime now)
    {
        task.Title = form.Title.Trim();
        task.IdZBucket = form.BucketId;
        task.Description = Clean(form.Description);
        task.IdZPriority = form.PriorityId;
        task.DueDate = form.DueDate;
        task.RequestedBy = Clean(form.RequestedBy);
        task.RequestedOn = form.RequestedOn;
        task.RequestReason = Clean(form.RequestReason);
        task.ModifiedBy = userId;
        task.ModifiedAt = now;
    }

    private static TaskItem CreateChecklistItem(int taskId, ChecklistForm form, int userId, DateTime now) => new()
    {
        IdTask = taskId,
        Title = form.Title.Trim(),
        Description = Clean(form.Description),
        IsCompleted = 0,
        IsClientDeploy = form.IsClientDeploy,
        IsActive = 1,
        CreatedBy = userId,
        ModifiedBy = userId,
        CreatedAt = now,
        ModifiedAt = now
    };

    private static void ApplyProject(Project project, ProjectForm form, int userId, DateTime now)
    {
        project.Name = form.Name.Trim();
        project.Description = Clean(form.Description);
        project.StartDate = form.StartDate;
        project.EndDate = form.EndDate;
        project.IdZProjectStatus = form.StatusId;
        project.ModifiedBy = userId;
        project.ModifiedAt = now;
    }

    private static void Validate(object value)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(value, new ValidationContext(value), errors, validateAllProperties: true))
        {
            throw new WorkspaceException(errors[0].ErrorMessage ?? "Verifică datele din formular.");
        }
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    internal static void EnsureAffected(int updated, string message)
    {
        if (updated == 0)
        {
            throw new WorkspaceException(message);
        }
    }

    private static void CheckVersion(DateTime? current, DateTime? expected)
    {
        if (current != expected)
        {
            throw new WorkspaceException("Datele au fost modificate între timp. Redeschide formularul și încearcă din nou.");
        }
    }

    internal static async Task SaveEditAsync(PlannerDbContext db)
    {
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new WorkspaceException("Datele au fost modificate între timp. Redeschide formularul și încearcă din nou.");
        }
    }
}
