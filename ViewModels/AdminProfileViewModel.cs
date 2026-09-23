using System.ComponentModel.DataAnnotations;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Administrator profile. Every change is gated by the current password.
/// </summary>
public class AdminProfileViewModel : IValidatableObject
{
    [Display(Name = "Current username")]
    public string Username { get; set; } = string.Empty;

    [StringLength(Admin.MaxUsernameLength, MinimumLength = 3,
        ErrorMessage = "Username must be between 3 and 50 characters.")]
    [RegularExpression(@"^[A-Za-z0-9._-]+$",
        ErrorMessage = "Use letters, numbers, dots, underscores or hyphens only.")]
    [Display(Name = "New username")]
    public string? NewUsername { get; set; }

    [Required(ErrorMessage = "Current password is required.")]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be between 8 and 100 characters.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,100}$",
        ErrorMessage = "Password must include at least one letter and one number.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string? NewPassword { get; set; }

    [Compare(nameof(NewPassword), ErrorMessage = "New passwords do not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm new password")]
    public string? ConfirmNewPassword { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(NewUsername) && string.IsNullOrWhiteSpace(NewPassword))
        {
            yield return new ValidationResult(
                "Enter a new username or a new password.",
                new[] { nameof(NewUsername), nameof(NewPassword) });
        }

        if (!string.IsNullOrWhiteSpace(NewPassword) && string.IsNullOrWhiteSpace(ConfirmNewPassword))
        {
            yield return new ValidationResult(
                "Confirm the new password.",
                new[] { nameof(ConfirmNewPassword) });
        }
    }
}
