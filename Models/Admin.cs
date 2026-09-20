namespace StudentAttendanceTracker.Models;

/// <summary>
/// The single local administrator account. Only one row is ever stored.
/// </summary>
public class Admin
{
    public const int SingletonId = 1;
    public const int MaxUsernameLength = 50;

    // Development/demo credentials only. Seeded accounts are usable immediately.
    public const string DemoUsername = "admin";
    public const string DemoPassword = "admin";

    public int Id { get; set; } = SingletonId;

    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Uppercase, trimmed username used for case-insensitive lookup without storing plaintext passwords.
    /// </summary>
    public string UsernameNormalized { get; set; } = string.Empty;

    /// <summary>
    /// ASP.NET Core Identity password hash. Plaintext passwords are never stored.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }

    public int FailedLoginAttempts { get; set; }

    public DateTimeOffset? LockoutEnd { get; set; }

    /// <summary>
    /// Retained for schema compatibility; it no longer controls sign-in or navigation.
    /// </summary>
    public bool MustChangePassword { get; set; }
}
