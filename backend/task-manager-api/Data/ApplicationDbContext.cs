using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Models.Entities;

namespace TaskManagerApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Models.Entities.Task> Tasks { get; set; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries()
            .Where(e => (e.Entity is User || e.Entity is Category || e.Entity is Models.Entities.Task) 
                && (e.State == EntityState.Modified || e.State == EntityState.Added));

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity is User user)
                {
                    user.CreatedAt = DateTime.UtcNow;
                    user.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is Category category)
                {
                    category.CreatedAt = DateTime.UtcNow;
                    category.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is Models.Entities.Task task)
                {
                    task.CreatedAt = DateTime.UtcNow;
                    task.UpdatedAt = DateTime.UtcNow;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                if (entry.Entity is User user)
                    user.UpdatedAt = DateTime.UtcNow;
                else if (entry.Entity is Category category)
                    category.UpdatedAt = DateTime.UtcNow;
                else if (entry.Entity is Models.Entities.Task task)
                    task.UpdatedAt = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", "task-manager");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Username)
                .IsUnique()
                .HasDatabaseName("idx_users_username");

            entity.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("idx_users_email");

            entity.HasIndex(e => e.IsActive)
                .HasDatabaseName("idx_users_isactive");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories", "task-manager");
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("idx_categories_name");

            entity.HasIndex(e => e.IsActive)
                .HasDatabaseName("idx_categories_isactive");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);
        });

        // Task configuration
        modelBuilder.Entity<Models.Entities.Task>(entity =>
        {
            entity.ToTable("Tasks", "task-manager");
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.CategoryId)
                .HasDatabaseName("idx_tasks_category");

            entity.HasIndex(e => e.CreatedByUserId)
                .HasDatabaseName("idx_tasks_created_by");

            entity.HasIndex(e => e.Status)
                .HasDatabaseName("idx_tasks_status");

            entity.HasIndex(e => e.Priority)
                .HasDatabaseName("idx_tasks_priority");

            entity.HasIndex(e => e.DueDate)
                .HasDatabaseName("idx_tasks_due_date");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.Status)
                .HasDefaultValue("Pending");

            entity.Property(e => e.Priority)
                .HasDefaultValue("Medium");

            // Relationships
            entity.HasOne(t => t.Category)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
