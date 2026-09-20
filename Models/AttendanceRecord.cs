using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceTracker.Models;

/// <summary>
/// A single daily attendance entry for a student.
/// </summary>
public class AttendanceRecord
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Student is required.")]
    [Display(Name = "Student")]
    public int StudentId { get; set; }

    public Student Student { get; set; } = null!;

    [DataType(DataType.Date)]
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "Attendance status is required.")]
    [EnumDataType(typeof(AttendanceStatus), ErrorMessage = "Select a valid attendance status.")]
    public AttendanceStatus Status { get; set; }

    [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
    public string? Remarks { get; set; }

    [Display(Name = "Created At")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
