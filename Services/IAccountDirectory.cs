namespace StudentAttendanceTracker.Services;

/// <summary>
/// Cross-account username lookup. Prevents the same username from existing in both roles.
/// </summary>
public interface IAccountDirectory
{
    Task<bool> AdminUsernameExistsAsync(string username);

    Task<bool> StudentUsernameExistsAsync(string username, int? excludeAccountId = null);

    Task<bool> AnyUsernameExistsAsync(string username, int? excludeStudentAccountId = null);
}
