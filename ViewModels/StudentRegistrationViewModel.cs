using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Public self-registration form for a student linked to an existing student record.
/// </summary>
public class StudentRegistrationViewModel
{
    [Required(ErrorMessage = "Student code is required.")]
    [StringLength(32, ErrorMessage = "Student code cannot exceed 32 characters.")]
    [Display(Name = "Student Code")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Registered email or phone number is required.")]
    [StringLength(256, ErrorMessage = "Contact information cannot exceed 256 characters.")]
    [Display(Name = "Registered Email or Phone")]
    public string Contact { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "Username must be between 3 and 50 characters.")]
    [RegularExpression(@"^[A-Za-z0-9._-]+$",
        ErrorMessage = "Use letters, numbers, dots, underscores or hyphens only.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be between 8 and 100 characters.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$",
        ErrorMessage = "Password must include at least one letter and one number.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm the password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
