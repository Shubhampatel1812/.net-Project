using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// All data displayed in the student portal. The linked StudentId comes only from
/// the authenticated account record, never from a request value.
/// </summary>
public class StudentPortalViewModel
{
    public int StudentId { get; init; }

    public string Username { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string StudentCode { get; init; } = string.Empty;

    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    public DateOnly EnrollmentDate { get; init; }

    public string? Email { get; init; }

    public string? PhoneNumber { get; init; }

    public int TotalRecords { get; init; }

    public int PresentCount { get; init; }

    public int AbsentCount { get; init; }

    public int LateCount { get; init; }

    public int ExcusedCount { get; init; }

    public int CountedRecords =>
        AttendanceMetrics.CountedRecords(PresentCount, AbsentCount, LateCount);

    public double? AttendancePercentage =>
        AttendanceMetrics.Percentage(PresentCount, AbsentCount, LateCount);

    public int AttendanceThreshold { get; init; } = ApplicationSetting.DefaultAttendanceThreshold;

    public bool IsLowAttendance => AttendancePercentage.HasValue &&
                                   AttendancePercentage.Value < AttendanceThreshold;

    public DateOnly? SelectedDate { get; init; }

    public bool IsFiltered => SelectedDate.HasValue;

    public IReadOnlyList<AttendanceHistoryItemViewModel> History { get; init; } =
        new List<AttendanceHistoryItemViewModel>();
}
