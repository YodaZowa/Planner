using Microsoft.EntityFrameworkCore;

namespace Planner.Data;

public sealed class PlannerDbContext(DbContextOptions<PlannerDbContext> options) : DbContext(options)
{
    public DbSet<ClientAttachment> ClientAttachments => Set<ClientAttachment>();
    public DbSet<ClientNote> ClientNotes => Set<ClientNote>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Meeting> Meetings => Set<Meeting>();
    public DbSet<ProjectAttachment> ProjectAttachments => Set<ProjectAttachment>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<ProjectNote> ProjectNotes => Set<ProjectNote>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskAttachment> TaskAttachments => Set<TaskAttachment>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<TaskNote> TaskNotes => Set<TaskNote>();
    public DbSet<PlannerTask> Tasks => Set<PlannerTask>();
    public DbSet<PlannerUser> Users => Set<PlannerUser>();

    public DbSet<AttachmentType> AttachmentTypes => Set<AttachmentType>();
    public DbSet<TaskBucket> TaskBuckets => Set<TaskBucket>();
    public DbSet<MeetingType> MeetingTypes => Set<MeetingType>();
    public DbSet<TaskPriority> TaskPriorities => Set<TaskPriority>();
    public DbSet<ProjectStatus> ProjectStatuses => Set<ProjectStatus>();
    public DbSet<TaskStatus> TaskStatuses => Set<TaskStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AttachmentType>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("z_attachment_type_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<TaskBucket>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("z_bucket_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<MeetingType>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("z_meeting_type_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<TaskPriority>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("z_priority_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<ProjectStatus>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("z_project_status_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<TaskStatus>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("z_task_status_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<ClientAttachment>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("client_attachments_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<ClientNote>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("client_notes_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("clients_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<Meeting>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("meetings_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.Version).IsRowVersion();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<ProjectAttachment>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("project_attachments_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("project_members_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<ProjectNote>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("project_notes_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("projects_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
            entity.Property(row => row.ModifiedAt).IsConcurrencyToken();
        });

        modelBuilder.Entity<TaskAttachment>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("task_attachments_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("task_item_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsCompleted).HasDefaultValue(0);
            entity.Property(row => row.IsClientDeploy).HasDefaultValue(false);
            entity.HasIndex(row => row.IdTask).IsUnique().HasDatabaseName("task_item_one_client_deploy")
                .HasFilter("is_client_deploy AND is_active = 1");
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<TaskNote>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("task_notes_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });

        modelBuilder.Entity<PlannerTask>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("tasks_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
            entity.Property(row => row.ModifiedAt).IsConcurrencyToken();
        });

        modelBuilder.Entity<PlannerUser>(entity =>
        {
            entity.HasKey(row => row.Id).HasName("users_pkey");
            entity.Property(row => row.Id).UseSerialColumn();
            entity.Property(row => row.IsActive).HasDefaultValue(1);
        });
    }
}
