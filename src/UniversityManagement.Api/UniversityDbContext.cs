using Microsoft.EntityFrameworkCore;

namespace UniversityManagement.Api;

public class UniversityDbContext : DbContext
{
    public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options)
    {
    }

    public DbSet<CourseRow> Courses => Set<CourseRow>();
    public DbSet<EnrollmentRow> Enrollments => Set<EnrollmentRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EnrollmentRow>()
            .Property(e => e.Status)
            .HasConversion<string>();

        modelBuilder.Entity<EnrollmentRow>()
            .HasIndex(e => new { e.CourseId, e.StudentId })
            .IsUnique();

        modelBuilder.Entity<CourseRow>().HasData(UniversitySeed.GetCourses());
        modelBuilder.Entity<EnrollmentRow>().HasData(UniversitySeed.GetEnrollments());
    }
}
