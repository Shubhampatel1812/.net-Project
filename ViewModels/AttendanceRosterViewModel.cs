using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Daily attendance marking page: selection criteria plus the loaded roster.
/// </summary>
public class AttendanceRosterViewModel
{
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public string? ClassName { get; set; }

    public string? Section { get; set; }

    public bool RosterLoaded { get; set; }

    public IReadOnlyList<AttendanceRosterItemViewModel> Students { get; set; } =
        new List<AttendanceRosterItemViewModel>();

    public IReadOnlyList<string> Classes { get; set; } = new List<string>();

    public IReadOnlyList<string> Sections { get; set; } = new List<string>();

    public int PresentCount => Students.Count(item => item.Status == AttendanceStatus.Present);

    public int AbsentCount => Students.Count(item => item.Status == AttendanceStatus.Absent);

    public int LateCount => Students.Count(item => item.Status == AttendanceStatus.Late);

    public int ExcusedCount => Students.Count(item => item.Status == AttendanceStatus.Excused);

    public int UnmarkedCount => Students.Count(item => item.Status is null);

    public bool CanSave => RosterLoaded && Students.Count > 0;
}
