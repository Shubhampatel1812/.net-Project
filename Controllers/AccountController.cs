using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.Services;
using StudentAttendanceTracker.ViewModels;
using AppAuthenticationService = StudentAttendanceTracker.Services.IAuthenticationService;

namespace StudentAttendanceTracker.Controllers;

/// <summary>
/// Shared sign-in, student registration, optional password change, access-denied and POST-only logout.
/// </summary>
public class AccountController : Controller
{
    private readonly AppAuthenticationService _authenticationService;
    private readonly IAdminService _adminService;
    private readonly IStudentAccountService _studentAccountService;

    public AccountController(
        AppAuthenticationService authenticationService,
        IAdminService adminService,
        IStudentAccountService studentAccountService)
    {
        _authenticationService = authenticationService;
        _adminService = adminService;
        _studentAccountService = studentAccountService;
    }

    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectForRole(GetRole(), returnUrl);
        }

        ViewData["Title"] = "Sign in";
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        ViewData["Title"] = "Sign in";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authenticationService.AuthenticateAsync(model.Username, model.Password);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Invalid username or password.");
            model.Password = string.Empty;
            return View(model);
        }

        await SignInAsync(result);
        return RedirectForRole(result.Role, model.ReturnUrl);
    }

    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectForRole(GetRole(), returnUrl);
        }

        ViewData["Title"] = "Student registration";
        return View(new StudentRegistrationViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(StudentRegistrationViewModel model)
    {
        ViewData["Title"] = "Student registration";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _studentAccountService.RegisterAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The account could not be created.");
            model.Password = string.Empty;
            model.ConfirmPassword = string.Empty;
            return View(model);
        }

        return RedirectToAction(nameof(Login));
    }

    public async Task<IActionResult> ChangePassword()
    {
        var context = await BuildChangePasswordContextAsync();
        if (context is null)
        {
            return await SignOutAndRedirect();
        }

        return View(new ChangePasswordViewModel
        {
            Username = context.Value.Username,
            Role = context.Value.Role
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var context = await BuildChangePasswordContextAsync();
        if (context is null)
        {
            return await SignOutAndRedirect();
        }

        model.Username = context.Value.Username;
        model.Role = context.Value.Role;

        if (!ModelState.IsValid)
        {
            ClearSecrets(model);
            return View(model);
        }

        AccountActionResult result;
        if (context.Value.Role == AppRoles.Admin)
        {
            result = await _adminService.ChangePasswordAsync(
                context.Value.AccountId,
                model.CurrentPassword,
                model.NewPassword);
        }
        else
        {
            result = await _studentAccountService.ChangePasswordAsync(
                context.Value.AccountId,
                model.CurrentPassword,
                model.NewPassword);
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Password could not be changed.");
            ClearSecrets(model);
            return View(model);
        }

        await SignInAsync(
            context.Value.Username,
            context.Value.Role,
            context.Value.AccountId,
            context.Value.StudentId,
            context.Value.DisplayName);

        TempData["Success"] = "Password changed successfully.";
        return RedirectForRole(context.Value.Role, null);
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        ViewData["Title"] = "Access denied";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private async Task<(int AccountId, string Username, string Role, int? StudentId, string? DisplayName)?> BuildChangePasswordContextAsync()
    {
        var role = GetRole();
        var accountId = GetAccountId();
        if (role is null || accountId is null)
        {
            return null;
        }

        if (role == AppRoles.Admin)
        {
            var username = await _adminService.GetUsernameAsync();
            return username is null
                ? null
                : (accountId.Value, username, role, null, (string?)username);
        }

        if (role == AppRoles.Student)
        {
            var account = await _studentAccountService.GetWithStudentAsync(accountId.Value);
            if (account?.Student is null)
            {
                return null;
            }

            return (account.Id, account.Username, role, account.StudentId,
                account.Student.FirstName + " " + account.Student.LastName);
        }

        return null;
    }

    private async Task SignInAsync(AuthenticationResult result) =>
        await SignInAsync(
            result.Username!,
            result.Role!,
            result.AccountId,
            result.StudentId,
            result.DisplayName);

    private async Task SignInAsync(
        string username,
        string role,
        int accountId,
        int? studentId,
        string? displayName)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, accountId.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.Name, username),
            new(ClaimTypes.Role, role)
        };

        if (role == AppRoles.Student && studentId.HasValue)
        {
            claims.Add(new Claim(AppClaimTypes.StudentId,
                studentId.Value.ToString(CultureInfo.InvariantCulture)));
        }

        if (!string.IsNullOrWhiteSpace(displayName))
        {
            claims.Add(new Claim(ClaimTypes.GivenName, displayName));
        }

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme,
            ClaimTypes.Name,
            ClaimTypes.Role);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }

    private IActionResult RedirectForRole(string? role, string? returnUrl)
    {
        var normalized = returnUrl?.Trim();
        if (!string.IsNullOrWhiteSpace(normalized) &&
            Url.IsLocalUrl(normalized) &&
            !IsAuthPage(normalized))
        {
            var studentReturn = normalized.StartsWith("/StudentPortal", StringComparison.OrdinalIgnoreCase) ||
                                normalized.StartsWith("/Account/ChangePassword", StringComparison.OrdinalIgnoreCase);
            var adminReturn = !normalized.StartsWith("/StudentPortal", StringComparison.OrdinalIgnoreCase);

            if ((role == AppRoles.Student && studentReturn) ||
                (role == AppRoles.Admin && adminReturn))
            {
                return Redirect(normalized);
            }
        }

        return role == AppRoles.Student
            ? Redirect("/StudentPortal")
            : RedirectToAction("Index", "Home");
    }

    private static bool IsAuthPage(string url) =>
        url.StartsWith("/Account/Login", StringComparison.OrdinalIgnoreCase) ||
        url.StartsWith("/Account/Register", StringComparison.OrdinalIgnoreCase) ||
        url.StartsWith("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase) ||
        url.StartsWith("/Account/Logout", StringComparison.OrdinalIgnoreCase);

    private string? GetRole() => User.FindFirst(ClaimTypes.Role)?.Value;

    private int? GetAccountId() =>
        int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;

    private async Task<IActionResult> SignOutAndRedirect()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private static void ClearSecrets(ChangePasswordViewModel model)
    {
        model.CurrentPassword = string.Empty;
        model.NewPassword = string.Empty;
        model.ConfirmNewPassword = string.Empty;
    }
}
