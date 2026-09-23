using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// One daily or monthly point used by the report charts.
/// </summary>
public class TrendPointViewModel
{
    public string Label { get; init; } = string.Empty;

    public string Tooltip { get; init; } = string.Empty;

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
