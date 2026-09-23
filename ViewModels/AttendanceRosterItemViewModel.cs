using System.ComponentModel.DataAnnotations;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// One row of the daily attendance roster.
/// </summary>
public class AttendanceRosterItemViewModel
{
    public int StudentId { get; init; }

    public string StudentCode { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string ClassName { get; init; } = string.Empty;

    public string Section { get; init; } = string.Empty;

    /// <summary>
    /// Null when no record exists yet for the selected date.
    /// </summary>
    public AttendanceStatus? Status { get; init; }

    public string? Remarks { get; init; }

    public bool HasExistingRecord { get; init; }
}
