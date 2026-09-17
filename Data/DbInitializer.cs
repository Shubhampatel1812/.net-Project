using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.Data;

/// <summary>
/// Applies pending Entity Framework Core migrations on application startup and performs
/// idempotent first-run seeding only when the account tables are empty.
/// </summary>
public static class DbInitializer
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Migrations create the schema on a new database and upgrade an existing one
        // without discarding data. EnsureCreated is deliberately not used.
        context.Database.Migrate();
        SeedDemoAccounts(context);
    }

    private static void SeedDemoAccounts(ApplicationDbContext context)
    {
        var adminHasher = new PasswordHasher<Admin>();
        if (!context.Admins.Any())
        {
            var admin = new Admin
            {
                Id = Admin.SingletonId,
                Username = Admin.DemoUsername,
                UsernameNormalized = Admin.DemoUsername.ToUpperInvariant(),
                CreatedAt = DateTimeOffset.UtcNow,
                FailedLoginAttempts = 0,
                MustChangePassword = false
            };
            admin.PasswordHash = adminHasher.HashPassword(admin, Admin.DemoPassword);
            context.Admins.Add(admin);
        }

        if (!context.StudentAccounts.Any())
        {
            var student = context.Students
                .SingleOrDefault(candidate => candidate.StudentCode == StudentAccount.DemoStudentCode);

            if (student is null)
            {
                student = new Student
                {
                    StudentCode = StudentAccount.DemoStudentCode,
                    FirstName = "Demo",
                    LastName = "Student",
                    ClassName = "Demo",
                    Section = "A",
                    EnrollmentDate = new DateOnly(2026, 1, 1),
                    IsActive = true
                };
                context.Students.Add(student);
            }

            var account = new StudentAccount
            {
                Student = student,
                Username = StudentAccount.DemoUsername,
                UsernameNormalized = StudentAccount.DemoUsername.ToUpperInvariant(),
                IsActive = true,
                MustChangePassword = false,
                CreatedAt = DateTimeOffset.UtcNow,
                FailedLoginAttempts = 0
            };
            var studentHasher = new PasswordHasher<StudentAccount>();
            account.PasswordHash = studentHasher.HashPassword(account, StudentAccount.DemoPassword);
            context.StudentAccounts.Add(account);
        }

        context.SaveChanges();
    }
}
