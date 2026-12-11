using Microsoft.EntityFrameworkCore;
using StudentBalance.Domain.Entities;

namespace StudentBalance.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    public DbSet<MoodEntry> MoodEntries => Set<MoodEntry>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");

            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                .IsRequired();

            entity.Property(s => s.Group)
                .IsRequired();

            entity.Property(s => s.Course)
                .IsRequired();

            entity.Property(s => s.CreatedAt)
                .IsRequired();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Students_Course",
                    "Course BETWEEN 1 AND 4");
            });
        });

        modelBuilder.Entity<MoodEntry>(entity =>
        {
            entity.ToTable("MoodEntries");

            entity.HasKey(m => m.Id);

            entity.Property(m => m.Date)
                .IsRequired();

            entity.Property(m => m.Score)
                .IsRequired();

            entity.Property(m => m.Comment)
                .IsRequired(false);

            entity.HasOne(m => m.Student)
                .WithMany(s => s.MoodEntries)
                .HasForeignKey(m => m.StudentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(m => new
            {
                m.StudentId,
                m.Date
            })
            .IsUnique();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_MoodEntries_Score",
                    "Score BETWEEN 1 AND 5");
            });
        });
    }
}
