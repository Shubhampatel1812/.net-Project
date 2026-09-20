namespace StudentAttendanceTracker.Models;

/// <summary>
/// Represents the recorded attendance state for a student on a given day.
/// </summary>
public enum AttendanceStatus
{
    Present,
    Absent,
    Late,
    Excused
}
