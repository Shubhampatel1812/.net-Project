using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <inheritdoc />
public class StudentAccountService : IStudentAccountService
{
    private const int MaximumFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private const string InvalidCredentials = "Invalid username or password.";

    private readonly ApplicationDbContext _context;
    private readonly IAccountDirectory _directory;
    private readonly PasswordHasher<StudentAccount> _passwordHasher = new();

    public StudentAccountService(ApplicationDbContext context, IAccountDirectory directory)
    {
        _context = context;
        _directory = directory;
    }

    public async Task<IReadOnlyList<StudentAccountListItemViewModel>> GetAccountsAsync()
    {
        var rows = await (from student in _context.Students.AsNoTracking()
                          join account in _context.StudentAccounts.AsNoTracking()
                              on student.Id equals account.StudentId into accounts
                          from account in accounts.DefaultIfEmpty()
                          orderby student.LastName, student.FirstName, student.StudentCode
                          select new { Student = student, Account = account })
            .ToListAsync();

        return rows.Select(row => new StudentAccountListItemViewModel
        {
            StudentId = row.Student.Id,
            StudentCode = row.Student.StudentCode,
            FullName = row.Student.FirstName + " " + row.Student.LastName,
            ClassName = row.Student.ClassName,
            Section = row.Student.Section,
            StudentIsActive = row.Student.IsActive,
            AccountId = row.Account?.Id,
            Username = row.Account?.Username,
            AccountIsActive = row.Account?.IsActive ?? false,
            LastLoginAt = row.Account?.LastLoginAt
        }).ToList();
    }

    public async Task<StudentAccountFormViewModel?> GetCreateFormAsync(int studentId) =>
        await _context.Students.AsNoTracking()
            .Where(student => student.Id == studentId)
            .Select(student => new StudentAccountFormViewModel
            {
                StudentId = student.Id,
                StudentCode = student.StudentCode,
                StudentName = student.FirstName + " " + student.LastName
            })
            .SingleOrDefaultAsync();

    public async Task<AccountActionResult> CreateAsync(StudentAccountFormViewModel model)
    {
        var student = await _context.Students
            .SingleOrDefaultAsync(candidate => candidate.Id == model.StudentId);
        if (student is null)
        {
            return AccountActionResult.Failure("The selected student record no longer exists.");
        }

        if (await _context.StudentAccounts.AnyAsync(account => account.StudentId == model.StudentId))
        {
            return AccountActionResult.Failure("This student already has a login account.");
        }

        var username = (model.Username ?? string.Empty).Trim();
        if (!PasswordRules.IsValidUsername(username))
        {
            return AccountActionResult.Failure(PasswordRules.UsernameError);
        }

        if (!PasswordRules.IsValidPassword(model.Password))
        {
            return AccountActionResult.Failure(PasswordRules.PasswordError);
        }

        if (await _directory.AnyUsernameExistsAsync(username))
        {
            return AccountActionResult.Failure("That username is already in use.");
        }

        var account = new StudentAccount
        {
            StudentId = student.Id,
            Username = username,
            UsernameNormalized = PasswordRules.Normalize(username),
            IsActive = true,
            MustChangePassword = false,
            CreatedAt = DateTimeOffset.UtcNow,
            FailedLoginAttempts = 0
        };
        account.PasswordHash = _passwordHasher.HashPassword(account, model.Password);

        _context.StudentAccounts.Add(account);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Unique indexes are the final guard against concurrent duplicate creation.
            return AccountActionResult.Failure(
                "The account could not be created. Check the username and whether the student already has an account.");
        }

        return AccountActionResult.Success();
    }

    public async Task<AccountActionResult> RegisterAsync(StudentRegistrationViewModel model)
    {
        var studentCode = PasswordRules.Normalize(model.StudentCode);
        var student = await _context.Students
            .SingleOrDefaultAsync(candidate =>
                candidate.StudentCode.ToUpper() == studentCode);

        if (student is null)
        {
            return AccountActionResult.Failure("No student record matches that student code.");
        }

        if (!student.IsActive)
        {
            return AccountActionResult.Failure("This student record is inactive. Contact the administrator.");
        }

        var contact = (model.Contact ?? string.Empty).Trim();
        var hasRegisteredContact = !string.IsNullOrWhiteSpace(student.Email) ||
                                   !string.IsNullOrWhiteSpace(student.PhoneNumber);
        if (!hasRegisteredContact)
        {
            return AccountActionResult.Failure(
                "This student has no registered email or phone number. Ask the administrator to update their contact information before registering.");
        }

        var contactMatches =
            string.Equals(student.Email?.Trim(), contact, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(student.PhoneNumber?.Trim(), contact, StringComparison.OrdinalIgnoreCase);
        if (!contactMatches)
        {
            return AccountActionResult.Failure(
                "The email or phone number does not match the registered contact information for this student.");
        }

        if (await _context.StudentAccounts.AnyAsync(account => account.StudentId == student.Id))
        {
            return AccountActionResult.Failure("This student already has a login account.");
        }

        var username = (model.Username ?? string.Empty).Trim();
        if (!PasswordRules.IsValidUsername(username))
        {
            return AccountActionResult.Failure(PasswordRules.UsernameError);
        }

        if (!PasswordRules.IsValidPassword(model.Password))
        {
            return AccountActionResult.Failure(PasswordRules.PasswordError);
        }

        if (!string.Equals(model.Password, model.ConfirmPassword, StringComparison.Ordinal))
        {
            return AccountActionResult.Failure("The passwords do not match.");
        }

        if (await _directory.AnyUsernameExistsAsync(username))
        {
            return AccountActionResult.Failure("That username is already in use.");
        }

        var account = new StudentAccount
        {
            StudentId = student.Id,
            Username = username,
            UsernameNormalized = PasswordRules.Normalize(username),
            IsActive = true,
            MustChangePassword = false,
            CreatedAt = DateTimeOffset.UtcNow,
            FailedLoginAttempts = 0
        };
        account.PasswordHash = _passwordHasher.HashPassword(account, model.Password);

        _context.StudentAccounts.Add(account);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return AccountActionResult.Failure(
                "The account could not be created. Check the username and whether the student already has an account.");
        }

        return AccountActionResult.Success();
    }

    public async Task<StudentPasswordResetViewModel?> GetResetFormAsync(int accountId) =>
        await _context.StudentAccounts.AsNoTracking()
            .Where(account => account.Id == accountId)
            .Select(account => new StudentPasswordResetViewModel
            {
                AccountId = account.Id,
                Username = account.Username,
                StudentName = account.Student.FirstName + " " + account.Student.LastName
            })
            .SingleOrDefaultAsync();

    public async Task<AccountActionResult> ResetPasswordAsync(StudentPasswordResetViewModel model)
    {
        var account = await _context.StudentAccounts
            .SingleOrDefaultAsync(candidate => candidate.Id == model.AccountId);
        if (account is null)
        {
            return AccountActionResult.Failure("Student account not found.");
        }

        if (!PasswordRules.IsValidPassword(model.NewPassword))
        {
            return AccountActionResult.Failure(PasswordRules.PasswordError);
        }

        account.PasswordHash = _passwordHasher.HashPassword(account, model.NewPassword);
        account.FailedLoginAttempts = 0;
        account.LockoutEnd = null;
        account.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return AccountActionResult.Success();
    }

    public async Task<AccountActionResult> SetActiveAsync(int accountId, bool isActive)
    {
        var account = await _context.StudentAccounts
            .Include(candidate => candidate.Student)
            .SingleOrDefaultAsync(candidate => candidate.Id == accountId);
        if (account is null)
        {
            return AccountActionResult.Failure("Student account not found.");
        }

        if (isActive && (account.Student is null || !account.Student.IsActive))
        {
            return AccountActionResult.Failure(
                "The linked student record is inactive, so this login cannot be enabled.");
        }

        account.IsActive = isActive;
        account.FailedLoginAttempts = 0;
        account.LockoutEnd = null;
        account.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return AccountActionResult.Success();
    }

    public Task<bool> HasAccountAsync(int studentId) =>
        _context.StudentAccounts.AnyAsync(account => account.StudentId == studentId);

    public async Task<AuthenticationResult> AuthenticateAsync(string username, string password)
    {
        var normalized = PasswordRules.Normalize(username);
        var account = await _context.StudentAccounts
            .Include(candidate => candidate.Student)
            .SingleOrDefaultAsync(candidate => candidate.UsernameNormalized == normalized);

        if (account is null || !account.IsActive || account.Student is null || !account.Student.IsActive)
        {
            return AuthenticationResult.Failure(InvalidCredentials);
        }

        var now = DateTimeOffset.UtcNow;
        if (account.LockoutEnd.HasValue && account.LockoutEnd.Value > now)
        {
            return AuthenticationResult.Locked("Too many failed attempts. Try again in 15 minutes.");
        }

        if (account.LockoutEnd.HasValue && account.LockoutEnd.Value <= now)
        {
            account.LockoutEnd = null;
            account.FailedLoginAttempts = 0;
        }

        var verification = _passwordHasher.VerifyHashedPassword(
            account, account.PasswordHash, password ?? string.Empty);

        if (verification is not PasswordVerificationResult.Success and
            not PasswordVerificationResult.SuccessRehashNeeded)
        {
            account.FailedLoginAttempts++;
            if (account.FailedLoginAttempts >= MaximumFailedAttempts)
            {
                account.FailedLoginAttempts = MaximumFailedAttempts;
                account.LockoutEnd = now.Add(LockoutDuration);
            }

            await _context.SaveChangesAsync();
            return AuthenticationResult.Failure(InvalidCredentials);
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            account.PasswordHash = _passwordHasher.HashPassword(account, password ?? string.Empty);
        }

        account.FailedLoginAttempts = 0;
        account.LockoutEnd = null;
        account.LastLoginAt = now;
        await _context.SaveChangesAsync();

        return AuthenticationResult.Success(
            account.Username,
            AppRoles.Student,
            account.Id,
            account.StudentId,
            account.Student.FirstName + " " + account.Student.LastName);
    }

    public Task<StudentAccount?> GetWithStudentAsync(int accountId) =>
        _context.StudentAccounts
            .Include(account => account.Student)
            .SingleOrDefaultAsync(account => account.Id == accountId);

    public async Task<AccountActionResult> ChangePasswordAsync(
        int accountId,
        string currentPassword,
        string newPassword)
    {
        var account = await _context.StudentAccounts
            .SingleOrDefaultAsync(candidate => candidate.Id == accountId);
        if (account is null)
        {
            return AccountActionResult.Failure("Student account not found.");
        }

        var currentVerification = _passwordHasher.VerifyHashedPassword(
            account, account.PasswordHash, currentPassword ?? string.Empty);
        if (currentVerification is not PasswordVerificationResult.Success and
            not PasswordVerificationResult.SuccessRehashNeeded)
        {
            return AccountActionResult.Failure("Current password is incorrect.");
        }

        if (!PasswordRules.IsValidPassword(newPassword))
        {
            return AccountActionResult.Failure(PasswordRules.PasswordError);
        }

        account.PasswordHash = _passwordHasher.HashPassword(account, newPassword);
        account.FailedLoginAttempts = 0;
        account.LockoutEnd = null;
        account.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return AccountActionResult.Success();
    }
}
