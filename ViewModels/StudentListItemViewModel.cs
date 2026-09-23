namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// A row in the student listing table.
/// </summary>
public class StudentListItemViewModel
{
    public int Id { get; init; }

    public string StudentCode { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string? PhoneNumber { get; init; }

    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    public DateOnly EnrollmentDate { get; init; }

    public bool IsActive { get; init; }
}
