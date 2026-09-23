using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Complete report dashboard for the selected filters.
/// </summary>
public class ReportsViewModel
{
    public ReportFilterViewModel Filter { get; set; } = new();

    public ReportSummaryViewModel Summary { get; set; } = new();

    public StatusDistributionViewModel Distribution { get; set; } = new();

    public IReadOnlyList<ClassReportRowViewModel> Classes { get; set; } =
        new List<ClassReportRowViewModel>();

    public PagedResult<StudentReportRowViewModel> Students { get; set; } = new();

    public IReadOnlyList<StudentReportRowViewModel> LowAttendanceStudents { get; set; } =
        new List<StudentReportRowViewModel>();

    public IReadOnlyList<TrendPointViewModel> DailyTrend { get; set; } =
        new List<TrendPointViewModel>();

    public IReadOnlyList<TrendPointViewModel> MonthlyTrend { get; set; } =
        new List<TrendPointViewModel>();

    public double LowAttendanceThreshold { get; set; } = AttendanceMetrics.DefaultLowAttendanceThreshold;

    public bool HasRecords => Summary.TotalRecords > 0;
}
