using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Aggregated attendance for one active student in the selected report scope.
/// </summary>
public class StudentReportRowViewModel
{
    public int StudentId { get; init; }

    public string StudentCode { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    public int TotalRecords { get; init; }

    public int PresentCount { get; init; }

    public int AbsentCount { get; init; }

    public int LateCount { get; init; }

    public int ExcusedCount { get; init; }

    public int CountedRecords =>
        AttendanceMetrics.CountedRecords(PresentCount, AbsentCount, LateCount);

    public double? AttendancePercentage =>
        AttendanceMetrics.Percentage(PresentCount, AbsentCount, LateCount);

    public bool IsLowAttendance(double threshold) =>
        CountedRecords > 0 &&
        AttendancePercentage is double percentage &&
        percentage < threshold;
}
