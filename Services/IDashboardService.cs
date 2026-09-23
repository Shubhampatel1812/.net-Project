using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Provides summary data for the dashboard.
/// </summary>
public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}
