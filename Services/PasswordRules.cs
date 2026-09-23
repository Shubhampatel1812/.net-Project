using System.Text.RegularExpressions;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Shared credential validation for admin and student accounts.
/// Demo seed passwords are the only deliberate exception and are applied by the seeder, not by user input.
/// </summary>
public static partial class PasswordRules
{
    public const int MaxUsernameLength = 50;
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 100;

    public const string UsernameError =
        "Username must be 3-50 characters and use letters, numbers, dots, underscores or hyphens.";

    public const string PasswordError =
        "Password must be 8-100 characters and include at least one letter and one number.";

    public static string Normalize(string? username) => (username ?? string.Empty).Trim().ToUpperInvariant();

    public static bool IsValidUsername(string? username) =>
        ValidUsernamePattern().IsMatch((username ?? string.Empty).Trim());

    public static bool IsValidPassword(string? password) =>
        ValidPasswordPattern().IsMatch(password ?? string.Empty);

    [GeneratedRegex(@"^[A-Za-z0-9._-]{3,50}$")]
    private static partial Regex ValidUsernamePattern();

    [GeneratedRegex(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$")]
    private static partial Regex ValidPasswordPattern();
}
