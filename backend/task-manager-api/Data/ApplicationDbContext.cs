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
    }
}
