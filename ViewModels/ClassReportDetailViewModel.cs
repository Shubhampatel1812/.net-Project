using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Detailed attendance report for one class and section.
/// </summary>
public class ClassReportDetailViewModel
{
    public ReportFilterViewModel Filter { get; set; } = new();

    public ClassReportRowViewModel Summary { get; set; } = new();

    public PagedResult<StudentReportRowViewModel> Students { get; set; } = new();

    public double LowAttendanceThreshold { get; set; } = AttendanceMetrics.DefaultLowAttendanceThreshold;
}
