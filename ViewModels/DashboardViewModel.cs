namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Data shown on the dashboard landing page.
/// </summary>
public class DashboardViewModel
{
    public int TotalStudents { get; init; }

    public int PresentToday { get; init; }

    public int AbsentToday { get; init; }

    public int LateToday { get; init; }

    public string AttendanceRate { get; init; } = "—";

    public string TodayLabel { get; init; } = string.Empty;
}
