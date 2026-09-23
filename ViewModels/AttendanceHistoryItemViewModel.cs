using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// One row on the attendance history page.
/// </summary>
public class AttendanceHistoryItemViewModel
{
    public int Id { get; init; }

    public int StudentId { get; init; }

    public string StudentCode { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    public DateOnly Date { get; init; }

    public AttendanceStatus Status { get; init; }

    public string? Remarks { get; init; }
}
