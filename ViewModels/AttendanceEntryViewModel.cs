using System.ComponentModel.DataAnnotations;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// A single submitted attendance entry from the marking form.
/// </summary>
public class AttendanceEntryViewModel
{
    [Required]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Select an attendance status.")]
    [EnumDataType(typeof(AttendanceStatus), ErrorMessage = "Select a valid attendance status.")]
    public AttendanceStatus Status { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }
}
