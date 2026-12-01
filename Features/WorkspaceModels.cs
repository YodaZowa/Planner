using System.ComponentModel.DataAnnotations;
using Planner.Data;

namespace Planner.Features;

internal sealed class ClientForm
{
    [Required(ErrorMessage = "Introdu numele clientului.")]
    [StringLength(200, ErrorMessage = "Numele poate avea cel mult 200 de caractere.")]
    public string Name { get; set; } = "";

    public string? Description { get; set; }
}

public sealed class ProjectForm
{
    [Required(ErrorMessage = "Introdu numele proiectului.")]
    [StringLength(200, ErrorMessage = "Numele poate avea cel mult 200 de caractere.")]
    public string Name { get; set; } = "";

    public string? Description { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? StatusId { get; set; }
}

public sealed class TaskForm
{
    [Required(ErrorMessage = "Introdu titlul taskului.")]
    [StringLength(200, ErrorMessage = "Titlul poate avea cel mult 200 de caractere.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Alege categoria taskului.")]
    public int? BucketId { get; set; }

    public string? Description { get; set; }
    public int? StatusId { get; set; }
    public int? PriorityId { get; set; }
    public DateOnly? DueDate { get; set; }

    [StringLength(200, ErrorMessage = "Numele solicitantului poate avea cel mult 200 de caractere.")]
    public string? RequestedBy { get; set; }

    public DateOnly? RequestedOn { get; set; }
    public string? RequestReason { get; set; }
}

internal sealed class ChecklistForm
{
    [Required(ErrorMessage = "Introdu titlul bifei.")]
    [StringLength(200, ErrorMessage = "Titlul poate avea cel mult 200 de caractere.")]
    public string Title { get; set; } = "";

    public string? Description { get; set; }
    public bool IsClientDeploy { get; set; }
}

public sealed record Choice(int Id, string Label);

internal sealed record ClientRow(int Id, string? Name, string? Description);

internal sealed record ProjectRow(
    int Id, string? Name, string? Description, string? Status, DateOnly? StartDate, DateOnly? EndDate);

internal sealed record ProjectListRow(
    int Id, string? Name, string? ClientName, string? Description, string? Status);

internal sealed record ClientPageData(ClientRow Client, bool CanCreateProject, List<ProjectRow> Projects);

internal sealed record ProjectPageData(
    Project Project, string? ClientName, string? Status, bool CanEdit, List<Choice> Statuses);

public sealed record TaskRow(
    int Id, int ProjectId, int? ParentId, string? Title, string? ParentTitle, string? ClientName,
    string? ProjectName, string? Category, string? Status, string? Priority, DateOnly? DueDate,
    DateOnly? CompletedAt, bool CanEdit);

public sealed record TaskChoices(List<Choice> Categories, List<Choice> Statuses, List<Choice> Priorities);

public sealed record TaskFilters(int? StatusId, int? CategoryId, int? PriorityId, DateOnly? DueFrom, DateOnly? DueTo)
{
    public bool IsActive => StatusId.HasValue || CategoryId.HasValue || PriorityId.HasValue ||
        DueFrom.HasValue || DueTo.HasValue;
}

public sealed record TaskListPage(IReadOnlyList<TaskRow> Rows, int Number, int Total)
{
    public const int Size = 10;
    public int PageCount => CountPages(Total);
    public int Offset => (Number - 1) * Size;

    internal static int CountPages(int total) => Math.Max(1, (total - 1) / Size + 1);
}

internal sealed record TaskPageData(
    PlannerTask Task, TaskRow Row, bool CanEdit, List<TaskItem> Checklist, List<TaskRow> Subtasks);

internal enum DashboardView { WeeklyFocus, All, InProgress, Urgent, Overdue, Upcoming }

public sealed record DashboardProject(int Id, string? Name, string? ClientName, int Total, int InProgress);

internal sealed record DashboardDeadline(DateOnly Date, int Count)
{
    public static List<DashboardDeadline> IncludeEmptyDays(
        IReadOnlyList<DashboardDeadline> deadlines, DateOnly start, DateOnly end)
    {
        var counts = deadlines.ToDictionary(day => day.Date, day => day.Count);
        return Enumerable.Range(0, end.DayNumber - start.DayNumber + 1).Select(start.AddDays)
            .Select(day => new DashboardDeadline(day, counts.GetValueOrDefault(day))).ToList();
    }
}

internal sealed record DashboardOverview(
    DateOnly Today, int Total, int InProgress, int Urgent, int Overdue,
    List<DashboardProject> TopTotal, List<DashboardProject> TopInProgress,
    List<DashboardDeadline> Deadlines, List<TaskRow> UrgentPreview)
{
    public int Upcoming => Deadlines.Sum(day => day.Count);
}

internal enum ReportMetric { Overdue, Urgent, CompletedLate }

internal sealed record ReportTotal(ReportMetric Metric, string Label, int Count);

internal sealed record ChangelogEntry(
    int TaskId, string? Title, string? Description, string? RequestedBy, DateOnly? RequestedOn,
    string? RequestReason, DateTimeOffset ImplementedAt);

internal sealed class WorkspaceException(string message) : Exception(message);
