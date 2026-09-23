using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Input model shared by the create and edit student forms.
/// </summary>
public class StudentFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Student code is required.")]
    [StringLength(32, ErrorMessage = "Student code cannot exceed 32 characters.")]
    [Display(Name = "Student Code")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(100, ErrorMessage = "First name cannot exceed 100 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(100, ErrorMessage = "Last name cannot exceed 100 characters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [RegularExpression(@"^[0-9+\-()\s]{7,20}$", ErrorMessage = "Enter a valid phone number (7–20 digits or + - ( ) characters).")]
    [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Class name is required.")]
    [StringLength(50, ErrorMessage = "Class name cannot exceed 50 characters.")]
    [Display(Name = "Class Name")]
    public string ClassName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Section is required.")]
    [StringLength(50, ErrorMessage = "Section cannot exceed 50 characters.")]
    [Display(Name = "Section")]
    public string Section { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enrollment date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Enrollment Date")]
    public DateOnly? EnrollmentDate { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
