using Microsoft.EntityFrameworkCore;
using TestOData.Models;

namespace TestOData.Data
{
    public class SchoolContext : DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Course)
                .WithMany(c => c.Grades)
                .HasForeignKey(g => g.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Students
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", EnrollmentDate = new DateTime(2023, 9, 1) },
                new Student { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", EnrollmentDate = new DateTime(2023, 9, 1) },
                new Student { Id = 3, FirstName = "Bob", LastName = "Johnson", Email = "bob.johnson@example.com", EnrollmentDate = new DateTime(2024, 1, 15) }
            );

            // Seed Courses
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Mathematics 101", Description = "Introduction to Mathematics", Credits = 3, CourseCode = "MATH101" },
                new Course { Id = 2, Title = "Computer Science 101", Description = "Introduction to Programming", Credits = 4, CourseCode = "CS101" },
                new Course { Id = 3, Title = "Physics 101", Description = "Introduction to Physics", Credits = 3, CourseCode = "PHYS101" }
            );

            // Seed Grades
            modelBuilder.Entity<Grade>().HasData(
                new Grade { Id = 1, StudentId = 1, CourseId = 1, GradeValue = 3.5m, LetterGrade = "B+", DateAssigned = new DateTime(2023, 12, 15) },
                new Grade { Id = 2, StudentId = 1, CourseId = 2, GradeValue = 4.0m, LetterGrade = "A", DateAssigned = new DateTime(2023, 12, 20) },
                new Grade { Id = 3, StudentId = 2, CourseId = 1, GradeValue = 3.0m, LetterGrade = "B", DateAssigned = new DateTime(2023, 12, 15) },
                new Grade { Id = 4, StudentId = 2, CourseId = 3, GradeValue = 3.7m, LetterGrade = "A-", DateAssigned = new DateTime(2024, 1, 10) },
                new Grade { Id = 5, StudentId = 3, CourseId = 2, GradeValue = 2.8m, LetterGrade = "B-", DateAssigned = new DateTime(2024, 5, 20) }
            );
        }
    }
}
