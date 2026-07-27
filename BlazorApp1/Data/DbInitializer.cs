using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Ensure database and tables are created in MySQL
        await context.Database.EnsureCreatedAsync();

        // Seed Teachers if empty
        if (!await context.Teachers.AnyAsync())
        {
            var teachers = new List<Teacher>
            {
                new() { FirstName = "Sarah", LastName = "Johnson", Email = "s.johnson@school.edu", Subject = "Mathematics" },
                new() { FirstName = "David", LastName = "Smith", Email = "d.smith@school.edu", Subject = "Physics" },
                new() { FirstName = "Emily", LastName = "Davis", Email = "e.davis@school.edu", Subject = "English Literature" },
                new() { FirstName = "Michael", LastName = "Brown", Email = "m.brown@school.edu", Subject = "History" }
            };
            await context.Teachers.AddRangeAsync(teachers);
            await context.SaveChangesAsync();
        }

        // Seed Students if empty
        if (!await context.Students.AnyAsync())
        {
            var students = new List<Student>
            {
                new() { FirstName = "Alice", LastName = "Williams", Email = "alice.w@student.edu", GradeLevel = "Grade 10", EnrollmentDate = DateTime.Today.AddDays(-120) },
                new() { FirstName = "Ethan", LastName = "Miller", Email = "ethan.m@student.edu", GradeLevel = "Grade 11", EnrollmentDate = DateTime.Today.AddDays(-90) },
                new() { FirstName = "Sophia", LastName = "Wilson", Email = "sophia.w@student.edu", GradeLevel = "Grade 9", EnrollmentDate = DateTime.Today.AddDays(-30) },
                new() { FirstName = "James", LastName = "Taylor", Email = "james.t@student.edu", GradeLevel = "Grade 12", EnrollmentDate = DateTime.Today.AddDays(-200) },
                new() { FirstName = "Olivia", LastName = "Anderson", Email = "olivia.a@student.edu", GradeLevel = "Grade 10", EnrollmentDate = DateTime.Today.AddDays(-15) }
            };
            await context.Students.AddRangeAsync(students);
            await context.SaveChangesAsync();
        }

        // Seed Courses if empty
        if (!await context.Courses.AnyAsync())
        {
            var mathTeacher = await context.Teachers.FirstOrDefaultAsync(t => t.Subject == "Mathematics");
            var physicsTeacher = await context.Teachers.FirstOrDefaultAsync(t => t.Subject == "Physics");
            var englishTeacher = await context.Teachers.FirstOrDefaultAsync(t => t.Subject == "English Literature");
            var historyTeacher = await context.Teachers.FirstOrDefaultAsync(t => t.Subject == "History");

            var courses = new List<Course>
            {
                new() { CourseName = "Algebra II", CourseCode = "MATH201", TeacherId = mathTeacher?.Id },
                new() { CourseName = "AP Physics C", CourseCode = "PHYS301", TeacherId = physicsTeacher?.Id },
                new() { CourseName = "World History", CourseCode = "HIST101", TeacherId = historyTeacher?.Id },
                new() { CourseName = "English Composition", CourseCode = "ENG102", TeacherId = englishTeacher?.Id }
            };
            await context.Courses.AddRangeAsync(courses);
            await context.SaveChangesAsync();
        }
    }
}
