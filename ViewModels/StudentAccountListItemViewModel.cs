namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// One row in the admin's student-account overview. Contains no password material.
/// </summary>
public class StudentAccountListItemViewModel
{
    public int StudentId { get; init; }

    public string StudentCode { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    public bool StudentIsActive { get; init; }

    public int? AccountId { get; init; }

    public string? Username { get; init; }

    public bool HasAccount => AccountId.HasValue;

    public bool AccountIsActive { get; init; }

    public DateTimeOffset? LastLoginAt { get; init; }
}
