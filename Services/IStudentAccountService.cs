using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Admin-managed student login accounts. Student records are never created here.
/// </summary>
public interface IStudentAccountService
{
    Task<IReadOnlyList<StudentAccountListItemViewModel>> GetAccountsAsync();

    Task<StudentAccountFormViewModel?> GetCreateFormAsync(int studentId);

    Task<AccountActionResult> CreateAsync(StudentAccountFormViewModel model);

    Task<AccountActionResult> RegisterAsync(StudentRegistrationViewModel model);

    Task<StudentPasswordResetViewModel?> GetResetFormAsync(int accountId);

    Task<AccountActionResult> ResetPasswordAsync(StudentPasswordResetViewModel model);

    Task<AccountActionResult> SetActiveAsync(int accountId, bool isActive);

    Task<bool> HasAccountAsync(int studentId);

    Task<AuthenticationResult> AuthenticateAsync(string username, string password);

    Task<StudentAccount?> GetWithStudentAsync(int accountId);

    Task<AccountActionResult> ChangePasswordAsync(
        int accountId,
        string currentPassword,
        string newPassword);
}
