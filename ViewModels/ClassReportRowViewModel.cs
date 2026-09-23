using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Aggregated attendance for one active class and section.
/// </summary>
public class ClassReportRowViewModel
{
    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    public int TotalStudents { get; init; }

    public int AttendanceRecords { get; init; }

    public int PresentCount { get; init; }

    public int AbsentCount { get; init; }

    public int LateCount { get; init; }

    public int ExcusedCount { get; init; }

    public int CountedRecords =>
        AttendanceMetrics.CountedRecords(PresentCount, AbsentCount, LateCount);

    public double? AttendancePercentage =>
        AttendanceMetrics.Percentage(PresentCount, AbsentCount, LateCount);
}
