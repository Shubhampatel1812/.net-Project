namespace StudentAttendanceTracker.Services;

/// <summary>
/// Operations for the single administrator account. No registration or roles are exposed.
/// </summary>
public interface IAdminService
{
    Task<bool> HasAdminAsync();

    Task<AuthenticationResult> AuthenticateAsync(string username, string password);

    Task<string?> GetUsernameAsync();

    Task<AdminActionResult> ChangeCredentialsAsync(
        int adminId,
        string currentPassword,
        string? newUsername,
        string? newPassword);

    Task<AdminActionResult> ChangePasswordAsync(
        int adminId,
        string currentPassword,
        string newPassword);
}
