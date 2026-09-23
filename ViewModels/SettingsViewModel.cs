using System.ComponentModel.DataAnnotations;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Persistent application settings editable by the administrator.
/// </summary>
public class SettingsViewModel
{
    [Required(ErrorMessage = "Institution name is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Institution name must be between 2 and 100 characters.")]
    [Display(Name = "Institution name")]
    public string InstitutionName { get; set; } = ApplicationSetting.DefaultInstitutionName;

    [StringLength(250, ErrorMessage = "Address must be 250 characters or fewer.")]
    [Display(Name = "Institution address (optional)")]
    public string? InstitutionAddress { get; set; }

    [StringLength(200, ErrorMessage = "Contact information must be 200 characters or fewer.")]
    [Display(Name = "Contact information (optional)")]
    public string? ContactInformation { get; set; }

    [Required(ErrorMessage = "Attendance threshold is required.")]
    [Range(1, 100, ErrorMessage = "Attendance threshold must be between 1 and 100.")]
    [Display(Name = "Low-attendance threshold (%)")]
    public int AttendanceThreshold { get; set; } = ApplicationSetting.DefaultAttendanceThreshold;

    [Display(Name = "Use compact tables")]
    public bool CompactTables { get; set; }
}
