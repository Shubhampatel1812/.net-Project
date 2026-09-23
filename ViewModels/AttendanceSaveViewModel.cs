using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Submitted daily attendance form.
/// </summary>
public class AttendanceSaveViewModel
{
    [Required(ErrorMessage = "Attendance date is required.")]
    [DataType(DataType.Date)]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Class is required.")]
    [StringLength(50)]
    public string ClassName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Section is required.")]
    [StringLength(50)]
    public string Section { get; set; } = string.Empty;

    [Required(ErrorMessage = "At least one student is required.")]
    [MinLength(1, ErrorMessage = "At least one student is required.")]
    public List<AttendanceEntryViewModel> Entries { get; set; } = new();
}
