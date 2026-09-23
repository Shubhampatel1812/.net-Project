using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Attendance summary and history for a single student.
/// </summary>
public class StudentAttendanceDetailViewModel
{
    public int StudentId { get; init; }

    public string StudentCode { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    public bool IsActive { get; init; }

    public int TotalRecords { get; init; }

    public int PresentCount { get; init; }

    public int AbsentCount { get; init; }

    public int LateCount { get; init; }

    public int ExcusedCount { get; init; }

    /// <summary>
    /// Number of records used in the percentage calculation (excused excluded).
    /// </summary>
    public int CountedRecords => AttendanceMetrics.CountedRecords(PresentCount, AbsentCount, LateCount);

    /// <summary>
    /// Uses the shared attendance calculation so detail and report views agree.
    /// </summary>
    public double? AttendancePercentage =>
        AttendanceMetrics.Percentage(PresentCount, AbsentCount, LateCount);

    public IReadOnlyList<AttendanceHistoryItemViewModel> History { get; init; } =
        new List<AttendanceHistoryItemViewModel>();
}
