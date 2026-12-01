using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Planner.Data;

[Table("z_attachment_type", Schema = "picklists")]
public sealed class AttachmentType
{
    [Column("id")]
    public int Id { get; set; }

    [Column("definition")]
    [MaxLength(100)]
    public string? Definition { get; set; }

    [Column("definition_long")]
    [MaxLength(500)]
    public string? DefinitionLong { get; set; }

    [Column("filter")]
    [MaxLength(100)]
    public string? Filter { get; set; }

    [Column("lov_filter")]
    public int? LovFilter { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("z_bucket", Schema = "picklists")]
public sealed class TaskBucket
{
    [Column("id")]
    public int Id { get; set; }

    [Column("definition")]
    [MaxLength(100)]
    public string? Definition { get; set; }

    [Column("definition_long")]
    [MaxLength(500)]
    public string? DefinitionLong { get; set; }

    [Column("filter")]
    [MaxLength(100)]
    public string? Filter { get; set; }

    [Column("lov_filter")]
    public int? LovFilter { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("z_meeting_type", Schema = "picklists")]
public sealed class MeetingType
{
    [Column("id")]
    public int Id { get; set; }

    [Column("definition")]
    [MaxLength(100)]
    public string? Definition { get; set; }

    [Column("definition_long")]
    [MaxLength(500)]
    public string? DefinitionLong { get; set; }

    [Column("filter")]
    [MaxLength(100)]
    public string? Filter { get; set; }

    [Column("lov_filter")]
    public int? LovFilter { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("z_priority", Schema = "picklists")]
public sealed class TaskPriority
{
    [Column("id")]
    public int Id { get; set; }

    [Column("definition")]
    [MaxLength(100)]
    public string? Definition { get; set; }

    [Column("definition_long")]
    [MaxLength(500)]
    public string? DefinitionLong { get; set; }

    [Column("filter")]
    [MaxLength(100)]
    public string? Filter { get; set; }

    [Column("lov_filter")]
    public int? LovFilter { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("z_project_status", Schema = "picklists")]
public sealed class ProjectStatus
{
    [Column("id")]
    public int Id { get; set; }

    [Column("definition")]
    [MaxLength(100)]
    public string? Definition { get; set; }

    [Column("definition_long")]
    [MaxLength(500)]
    public string? DefinitionLong { get; set; }

    [Column("filter")]
    [MaxLength(100)]
    public string? Filter { get; set; }

    [Column("lov_filter")]
    public int? LovFilter { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("z_task_status", Schema = "picklists")]
public sealed class TaskStatus
{
    [Column("id")]
    public int Id { get; set; }

    [Column("definition")]
    [MaxLength(100)]
    public string? Definition { get; set; }

    [Column("definition_long")]
    [MaxLength(500)]
    public string? DefinitionLong { get; set; }

    [Column("filter")]
    [MaxLength(100)]
    public string? Filter { get; set; }

    [Column("lov_filter")]
    public int? LovFilter { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}
