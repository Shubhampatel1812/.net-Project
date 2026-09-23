using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Administrator authentication and profile management. Uses ASP.NET Core Identity's
/// password hasher without adding the full Identity user-management stack.
/// </summary>
public class AdminService : IAdminService
{
    private const int MaximumFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private const string InvalidCredentials = "Invalid username or password.";

    private readonly ApplicationDbContext _context;
    private readonly IAccountDirectory _directory;
    private readonly PasswordHasher<Admin> _passwordHasher = new();

    public AdminService(ApplicationDbContext context, IAccountDirectory directory)
    {
        _context = context;
        _directory = directory;
    }

    public Task<bool> HasAdminAsync() =>
        _context.Admins.AnyAsync(admin => admin.Id == Admin.SingletonId);

    public async Task<AuthenticationResult> AuthenticateAsync(string username, string password)
    {
        var normalized = PasswordRules.Normalize(username);
        var admin = await _context.Admins.SingleOrDefaultAsync(candidate =>
            candidate.Id == Admin.SingletonId && candidate.UsernameNormalized == normalized);

        if (admin is null)
        {
            return AuthenticationResult.Failure(InvalidCredentials);
        }

        var now = DateTimeOffset.UtcNow;
        if (admin.LockoutEnd.HasValue && admin.LockoutEnd.Value > now)
        {
            return AuthenticationResult.Locked("Too many failed attempts. Try again in 15 minutes.");
        }

        if (admin.LockoutEnd.HasValue && admin.LockoutEnd.Value <= now)
        {
            admin.LockoutEnd = null;
            admin.FailedLoginAttempts = 0;
        }

        var verification = _passwordHasher.VerifyHashedPassword(
            admin, admin.PasswordHash, password ?? string.Empty);

        if (verification is not PasswordVerificationResult.Success and
            not PasswordVerificationResult.SuccessRehashNeeded)
        {
            admin.FailedLoginAttempts++;
            if (admin.FailedLoginAttempts >= MaximumFailedAttempts)
            {
                admin.FailedLoginAttempts = MaximumFailedAttempts;
                admin.LockoutEnd = now.Add(LockoutDuration);
            }

            await _context.SaveChangesAsync();
            return AuthenticationResult.Failure(InvalidCredentials);
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            admin.PasswordHash = _passwordHasher.HashPassword(admin, password ?? string.Empty);
        }

        admin.FailedLoginAttempts = 0;
        admin.LockoutEnd = null;
        admin.LastLoginAt = now;
        await _context.SaveChangesAsync();

        return AuthenticationResult.Success(
            admin.Username,
            AppRoles.Admin,
            admin.Id,
            displayName: admin.Username);
    }

    public async Task<string?> GetUsernameAsync() =>
        await _context.Admins
            .AsNoTracking()
            .Where(admin => admin.Id == Admin.SingletonId)
            .Select(admin => (string?)admin.Username)
            .SingleOrDefaultAsync();

    public async Task<AdminActionResult> ChangeCredentialsAsync(
        int adminId,
        string currentPassword,
        string? newUsername,
        string? newPassword)
    {
        var admin = await _context.Admins.SingleOrDefaultAsync(candidate => candidate.Id == adminId);
        if (admin is null)
        {
            return AdminActionResult.Failure("Administrator account not found.");
        }

        var currentVerification = _passwordHasher.VerifyHashedPassword(
            admin, admin.PasswordHash, currentPassword ?? string.Empty);
        if (currentVerification is not PasswordVerificationResult.Success and
            not PasswordVerificationResult.SuccessRehashNeeded)
        {
            // No changes are made when the current password is wrong, preventing accidental lockout.
            return AdminActionResult.Failure("Current password is incorrect.");
        }

        var trimmedUsername = string.IsNullOrWhiteSpace(newUsername) ? null : newUsername.Trim();
        if (trimmedUsername is not null && !PasswordRules.IsValidUsername(trimmedUsername))
        {
            return AdminActionResult.Failure(PasswordRules.UsernameError);
        }

        if (trimmedUsername is not null &&
            PasswordRules.Normalize(trimmedUsername) != admin.UsernameNormalized &&
            await _directory.AnyUsernameExistsAsync(trimmedUsername))
        {
            return AdminActionResult.Failure("That username is already in use.");
        }

        string? newHash = null;
        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            if (!PasswordRules.IsValidPassword(newPassword))
            {
                return AdminActionResult.Failure(PasswordRules.PasswordError);
            }

            newHash = _passwordHasher.HashPassword(admin, newPassword);
        }

        if (trimmedUsername is not null)
        {
            admin.Username = trimmedUsername;
            admin.UsernameNormalized = PasswordRules.Normalize(trimmedUsername);
        }

        if (newHash is not null)
        {
            admin.PasswordHash = newHash;
        }

        admin.UpdatedAt = DateTimeOffset.UtcNow;
        admin.FailedLoginAttempts = 0;
        admin.LockoutEnd = null;
        await _context.SaveChangesAsync();

        return AdminActionResult.Success(admin.Username);
    }

    public async Task<AdminActionResult> ChangePasswordAsync(
        int adminId,
        string currentPassword,
        string newPassword)
    {
        var admin = await _context.Admins.SingleOrDefaultAsync(candidate => candidate.Id == adminId);
        if (admin is null)
        {
            return AdminActionResult.Failure("Administrator account not found.");
        }

        var currentVerification = _passwordHasher.VerifyHashedPassword(
            admin, admin.PasswordHash, currentPassword ?? string.Empty);
        if (currentVerification is not PasswordVerificationResult.Success and
            not PasswordVerificationResult.SuccessRehashNeeded)
        {
            return AdminActionResult.Failure("Current password is incorrect.");
        }

        if (!PasswordRules.IsValidPassword(newPassword))
        {
            return AdminActionResult.Failure(PasswordRules.PasswordError);
        }

        admin.PasswordHash = _passwordHasher.HashPassword(admin, newPassword);
        admin.UpdatedAt = DateTimeOffset.UtcNow;
        admin.FailedLoginAttempts = 0;
        admin.LockoutEnd = null;
        await _context.SaveChangesAsync();

        return AdminActionResult.Success(admin.Username);
    }
}
