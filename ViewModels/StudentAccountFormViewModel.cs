using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Admin form for creating the one login account allowed for an existing student.
/// </summary>
public class StudentAccountFormViewModel
{
    public int StudentId { get; set; }

    [Display(Name = "Student")]
    public string StudentName { get; set; } = string.Empty;

    [Display(Name = "Student code")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "Username must be between 3 and 50 characters.")]
    [RegularExpression(@"^[A-Za-z0-9._-]+$",
        ErrorMessage = "Use letters, numbers, dots, underscores or hyphens only.")]
    [Display(Name = "Login username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Initial password is required.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be between 8 and 100 characters.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$",
        ErrorMessage = "Password must include at least one letter and one number.")]
    [DataType(DataType.Password)]
    [Display(Name = "Initial password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm the initial password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm initial password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
