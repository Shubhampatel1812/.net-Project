namespace StudentAttendanceTracker.Models;

/// <summary>
/// Maps attendance statuses to their CSS badge classes.
/// </summary>
public static class AttendanceStatusBadge
{
    public static string For(AttendanceStatus status) => status switch
    {
        AttendanceStatus.Present => "status-present",
        AttendanceStatus.Absent => "status-absent",
        AttendanceStatus.Late => "status-late",
        AttendanceStatus.Excused => "status-excused",
        _ => "status-inactive"
    };
}
