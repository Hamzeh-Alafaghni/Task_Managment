using Microsoft.EntityFrameworkCore;
using TaskManagement.Models;
using TaskEntity = TaskManagement.Models.Task;

namespace TaskManagement.DbContexts
{
    public class TaskManagementContext : DbContext
    {
        public TaskManagementContext(DbContextOptions<TaskManagementContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Lookup> Lookups { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
                entity.Property(u => u.HashedPassword).IsRequired().HasMaxLength(500);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Lookup>(entity =>
            {
                entity.HasKey(l => l.Id);
                entity.Property(l => l.MajorCode).IsRequired();
                entity.Property(l => l.MinorCode).IsRequired();
                entity.Property(l => l.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(l => new { l.MajorCode, l.MinorCode }).IsUnique();

                entity.HasData(
                    new Lookup { Id = 1, MajorCode = 1, MinorCode = 0, Name = "Task Status" },
                    new Lookup { Id = 2, MajorCode = 1, MinorCode = 1, Name = "Initiated" },
                    new Lookup { Id = 3, MajorCode = 1, MinorCode = 2, Name = "In Progress" },
                    new Lookup { Id = 4, MajorCode = 1, MinorCode = 3, Name = "Completed" },
                    new Lookup { Id = 5, MajorCode = 1, MinorCode = 4, Name = "Cancelled" });
            });

            modelBuilder.Entity<TaskEntity>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
                entity.Property(t => t.Description).HasMaxLength(1000);
                entity.Property(t => t.FromDate).IsRequired();
                entity.Property(t => t.ToDate).IsRequired();

                entity.HasOne(t => t.User)
                    .WithMany(u => u.Tasks)
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(t => t.Status)
                    .WithMany(l => l.Tasks)
                    .HasForeignKey(t => t.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
