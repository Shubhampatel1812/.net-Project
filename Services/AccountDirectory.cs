using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.Services;

/// <inheritdoc />
public class AccountDirectory : IAccountDirectory
{
    private readonly ApplicationDbContext _context;

    public AccountDirectory(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<bool> AdminUsernameExistsAsync(string username)
    {
        var normalized = PasswordRules.Normalize(username);
        return _context.Admins.AnyAsync(admin =>
            admin.UsernameNormalized == normalized);
    }

    public Task<bool> StudentUsernameExistsAsync(string username, int? excludeAccountId = null)
    {
        var normalized = PasswordRules.Normalize(username);
        return _context.StudentAccounts.AnyAsync(account =>
            account.UsernameNormalized == normalized &&
            (!excludeAccountId.HasValue || account.Id != excludeAccountId.Value));
    }

    public async Task<bool> AnyUsernameExistsAsync(
        string username,
        int? excludeStudentAccountId = null) =>
        await AdminUsernameExistsAsync(username) ||
        await StudentUsernameExistsAsync(username, excludeStudentAccountId);
}
