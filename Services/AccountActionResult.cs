namespace StudentAttendanceTracker.Services;

/// <summary>
/// User-facing outcome of an account management operation. Never contains secrets.
/// </summary>
public class AccountActionResult
{
    public bool Succeeded { get; init; }

    public string? Error { get; init; }

    public static AccountActionResult Success() => new() { Succeeded = true };

    public static AccountActionResult Failure(string error) => new() { Error = error };
}

/// <summary>
/// Outcome of a sign-in attempt. Role drives the post-login redirect.
/// </summary>
public sealed class AuthenticationResult
{
    public bool Succeeded { get; init; }

    public string? Error { get; init; }

    public bool IsLockedOut { get; init; }

    public string? Username { get; init; }

    public string? Role { get; init; }

    public int AccountId { get; init; }

    public int? StudentId { get; init; }

    public string? DisplayName { get; init; }

    public static AuthenticationResult Success(
        string username,
        string role,
        int accountId,
        int? studentId = null,
        string? displayName = null) => new()
        {
            Succeeded = true,
            Username = username,
            Role = role,
            AccountId = accountId,
            StudentId = studentId,
            DisplayName = displayName
        };

    public static AuthenticationResult Failure(string error) => new() { Error = error };

    public static AuthenticationResult Locked(string error) =>
        new() { Error = error, IsLockedOut = true };
}

/// <summary>
/// Retained for the administrator profile action while the profile view is admin-specific.
/// </summary>
public class AdminActionResult : AccountActionResult
{
    public string? Username { get; init; }

    public static AdminActionResult Success(string? username = null) =>
        new() { Succeeded = true, Username = username };

    public new static AdminActionResult Failure(string error) => new() { Error = error };
}

/// <summary>
/// Login outcome with a distinct flag for temporary lockout messaging.
/// </summary>
public sealed class AdminLoginResult : AdminActionResult
{
    public bool IsLockedOut { get; init; }

    public static AdminLoginResult Locked(string error) =>
        new() { Error = error, IsLockedOut = true };
}
