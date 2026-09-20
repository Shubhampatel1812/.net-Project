namespace StudentAttendanceTracker.Models;

/// <summary>
/// One login account belonging to exactly one existing Student record.
/// Student records themselves are never created or changed by the login flow.
/// </summary>
public class StudentAccount
{
    public const int MaxUsernameLength = 50;
    public const string DemoUsername = "student";
    public const string DemoPassword = "student";
    public const string DemoStudentCode = "DEMO001";

    public int Id { get; set; }

    public int StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public string Username { get; set; } = string.Empty;

    /// <summary>Trimmed uppercase username used for case-insensitive unique lookup.</summary>
    public string UsernameNormalized { get; set; } = string.Empty;

    /// <summary>ASP.NET Core Identity password hash. Plaintext is never stored.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public bool MustChangePassword { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    public int FailedLoginAttempts { get; set; }

    public DateTimeOffset? LockoutEnd { get; set; }
}
