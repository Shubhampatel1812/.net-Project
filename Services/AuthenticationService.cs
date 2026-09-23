namespace StudentAttendanceTracker.Services;

/// <inheritdoc />
public class AuthenticationService : IAuthenticationService
{
    private const string InvalidCredentials = "Invalid username or password.";

    private readonly IAccountDirectory _directory;
    private readonly IAdminService _adminService;
    private readonly IStudentAccountService _studentAccountService;

    public AuthenticationService(
        IAccountDirectory directory,
        IAdminService adminService,
        IStudentAccountService studentAccountService)
    {
        _directory = directory;
        _adminService = adminService;
        _studentAccountService = studentAccountService;
    }

    public async Task<AuthenticationResult> AuthenticateAsync(string username, string password)
    {
        if (await _directory.AdminUsernameExistsAsync(username))
        {
            return await _adminService.AuthenticateAsync(username, password);
        }

        if (await _directory.StudentUsernameExistsAsync(username))
        {
            return await _studentAccountService.AuthenticateAsync(username, password);
        }

        // Unknown usernames return the same message as a wrong password.
        return AuthenticationResult.Failure(InvalidCredentials);
    }
}
