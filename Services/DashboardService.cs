using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Calculates dashboard figures from the attendance store.
/// </summary>
public class DashboardService(ApplicationDbContext context) : IDashboardService
{
    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var totalStudents = await context.Students.CountAsync();

        var todaysStatuses = await context.AttendanceRecords
            .Where(record => record.Date == today)
            .Select(record => record.Status)
            .ToListAsync();

        var present = todaysStatuses.Count(status => status == AttendanceStatus.Present);
        var absent = todaysStatuses.Count(status => status == AttendanceStatus.Absent);
        var late = todaysStatuses.Count(status => status == AttendanceStatus.Late);
        var marked = todaysStatuses.Count;

        var rate = marked == 0
            ? "—"
            : $"{(double)(present + late) / marked * 100:0.#}%";

        return new DashboardViewModel
        {
            TotalStudents = totalStudents,
            PresentToday = present,
            AbsentToday = absent,
            LateToday = late,
            AttendanceRate = rate,
            TodayLabel = DateTime.Today.ToString("dddd, MMMM d, yyyy")
        };
    }
}
