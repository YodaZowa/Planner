using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Planner.Data;

[Table("client_attachments", Schema = "planner")]
public sealed class ClientAttachment
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_client")]
    public int? IdClient { get; set; }

    [Column("id_z_attachment_type")]
    public int? IdZAttachmentType { get; set; }

    [Column("filename")]
    [MaxLength(200)]
    public string? Filename { get; set; }

    [Column("file_type")]
    [MaxLength(200)]
    public string? FileType { get; set; }

    [Column("file_location")]
    [MaxLength(500)]
    public string? FileLocation { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("client_notes", Schema = "planner")]
public sealed class ClientNote
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_client")]
    public int? IdClient { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("completed_at")]
    public DateOnly? CompletedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("clients", Schema = "planner")]
public sealed class Client
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [MaxLength(200)]
    public string? Name { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("meetings", Schema = "planner")]
public sealed class Meeting
{
    [Column("id")]
    public int Id { get; set; }

    public uint Version { get; set; }

    [Column("id_client")]
    public int? IdClient { get; set; }

    [Column("id_project")]
    public int? IdProject { get; set; }

    [Column("title")]
    [MaxLength(200)]
    public string? Title { get; set; }

    [Column("start_date")]
    public DateOnly? StartDate { get; set; }

    [Column("end_date")]
    public DateOnly? EndDate { get; set; }

    [Column("id_z_meeting_type")]
    public int? IdZMeetingType { get; set; }

    [Column("purpose")]
    public string? Purpose { get; set; }

    [Column("participants")]
    public string? Participants { get; set; }

    [Column("conclusions")]
    public string? Conclusions { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp(0) without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp(0) without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("project_attachments", Schema = "planner")]
public sealed class ProjectAttachment
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_project")]
    public int? IdProject { get; set; }

    [Column("id_z_attachment_type")]
    public int? IdZAttachmentType { get; set; }

    [Column("filename")]
    [MaxLength(200)]
    public string? Filename { get; set; }

    [Column("file_type")]
    [MaxLength(200)]
    public string? FileType { get; set; }

    [Column("file_location")]
    [MaxLength(500)]
    public string? FileLocation { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("project_members", Schema = "planner")]
public sealed class ProjectMember
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_project")]
    public int? IdProject { get; set; }

    [Column("id_user")]
    public int? IdUser { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp(0) without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp(0) without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("project_notes", Schema = "planner")]
public sealed class ProjectNote
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_project")]
    public int? IdProject { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("completed_at")]
    public DateOnly? CompletedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("projects", Schema = "planner")]
public sealed class Project
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_client")]
    public int? IdClient { get; set; }

    [Column("name")]
    [MaxLength(200)]
    public string? Name { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("id_z_project_status")]
    public int? IdZProjectStatus { get; set; }

    [Column("start_date")]
    public DateOnly? StartDate { get; set; }

    [Column("end_date")]
    public DateOnly? EndDate { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("task_attachments", Schema = "planner")]
public sealed class TaskAttachment
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_task")]
    public int? IdTask { get; set; }

    [Column("id_z_attachment_type")]
    public int? IdZAttachmentType { get; set; }

    [Column("filename")]
    [MaxLength(200)]
    public string? Filename { get; set; }

    [Column("file_type")]
    [MaxLength(200)]
    public string? FileType { get; set; }

    [Column("file_location")]
    [MaxLength(500)]
    public string? FileLocation { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("task_item", Schema = "planner")]
public sealed class TaskItem
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_task")]
    public int? IdTask { get; set; }

    [Column("title")]
    [MaxLength(200)]
    public string? Title { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("sort_order")]
    public int? SortOrder { get; set; }

    [Column("is_completed")]
    public int? IsCompleted { get; set; }

    [Column("is_client_deploy")]
    public bool IsClientDeploy { get; set; }

    [Column("completed_at", TypeName = "timestamp with time zone")]
    public DateTimeOffset? CompletedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("task_notes", Schema = "planner")]
public sealed class TaskNote
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_task")]
    public int? IdTask { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("completed_at")]
    public DateOnly? CompletedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("tasks", Schema = "planner")]
public sealed class PlannerTask
{
    [Column("id")]
    public int Id { get; set; }

    [Column("id_project")]
    public int? IdProject { get; set; }

    [Column("id_parent_task")]
    public int? IdParentTask { get; set; }

    [Column("id_meeting")]
    public int? IdMeeting { get; set; }

    [Column("id_z_bucket")]
    public int? IdZBucket { get; set; }

    [Column("title")]
    [MaxLength(200)]
    public string? Title { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("requested_by")]
    [MaxLength(200)]
    public string? RequestedBy { get; set; }

    [Column("requested_on")]
    public DateOnly? RequestedOn { get; set; }

    [Column("request_reason")]
    public string? RequestReason { get; set; }

    [Column("id_z_task_status")]
    public int? IdZTaskStatus { get; set; }

    [Column("id_z_priority")]
    public int? IdZPriority { get; set; }

    [Column("due_date")]
    public DateOnly? DueDate { get; set; }

    [Column("completed_at")]
    public DateOnly? CompletedAt { get; set; }

    [Column("created_by")]
    public int? CreatedBy { get; set; }

    [Column("modified_by")]
    public int? ModifiedBy { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column("modified_at", TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}

[Table("users", Schema = "planner")]
public sealed class PlannerUser
{
    [Column("id")]
    public int Id { get; set; }

    [Column("user_name")]
    [MaxLength(200)]
    public string? UserName { get; set; }

    [Column("password")]
    [MaxLength(200)]
    public string? PasswordHash { get; set; }

    [Column("display_name")]
    [MaxLength(200)]
    public string? DisplayName { get; set; }

    [Column("email")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [Column("is_active")]
    public int? IsActive { get; set; }
}
