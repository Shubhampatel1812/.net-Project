namespace StudentAttendanceTracker.Models;

/// <summary>
/// The only two supported roles. Values are stored as role claims in the auth cookie.
/// </summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Student = "Student";

    public static readonly string[] All = { Admin, Student };
}

/// <summary>
/// Claim names used by the two-role authentication flow.
/// </summary>
public static class AppClaimTypes
{
    public const string StudentId = "StudentId";
}
