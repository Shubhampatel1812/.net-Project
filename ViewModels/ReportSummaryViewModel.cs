using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Headline figures for the currently selected report scope.
/// </summary>
public class ReportSummaryViewModel
{
    public int TotalActiveStudents { get; init; }

    public int TotalRecords { get; init; }

    public int PresentCount { get; init; }

    public int AbsentCount { get; init; }

    public int LateCount { get; init; }

    public int ExcusedCount { get; init; }

    public int CountedRecords =>
        AttendanceMetrics.CountedRecords(PresentCount, AbsentCount, LateCount);

    public double? AttendancePercentage =>
        AttendanceMetrics.Percentage(PresentCount, AbsentCount, LateCount);
}
