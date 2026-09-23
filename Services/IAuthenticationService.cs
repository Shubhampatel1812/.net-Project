namespace StudentAttendanceTracker.Services;

/// <summary>
/// Routes a username to the Admin or Student account store without exposing which store matched.
/// </summary>
public interface IAuthenticationService
{
    Task<AuthenticationResult> AuthenticateAsync(string username, string password);
}
