using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Credentials submitted from the shared Admin/Student sign-in page.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, ErrorMessage = "Username must be 50 characters or fewer.")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
