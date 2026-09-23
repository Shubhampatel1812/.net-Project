using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Read-only report and analytics operations over the attendance store.
/// </summary>
public interface IReportService
{
    Task<ReportsViewModel> GetReportsAsync(ReportFilterViewModel filter);

    Task<ClassReportDetailViewModel?> GetClassDetailAsync(
        ReportFilterViewModel filter,
        string className,
        string section);

    Task<IReadOnlyList<StudentReportRowViewModel>> GetStudentRowsForExportAsync(ReportFilterViewModel filter);

    Task<IReadOnlyList<ClassReportRowViewModel>> GetClassRowsForExportAsync(ReportFilterViewModel filter);
}
