using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.Services;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Controllers;

/// <summary>
/// Application settings and administrator profile for the single-computer installation.
/// </summary>
[Authorize(Roles = AppRoles.Admin)]
public class SettingsController : Controller
{
    private readonly IApplicationSettingsService _settingsService;
    private readonly IAdminService _adminService;

    public SettingsController(
        IApplicationSettingsService settingsService,
        IAdminService adminService)
    {
        _settingsService = settingsService;
        _adminService = adminService;
    }

    public async Task<IActionResult> Index()
    {
        SetViewData();
        return View(await BuildSettingsModelAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SettingsViewModel model)
    {
        SetViewData();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _settingsService.UpdateAsync(model);
        TempData["Success"] = "Application settings saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Profile()
    {
        var username = await _adminService.GetUsernameAsync();
        if (username is null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        SetViewData();
        return View(new AdminProfileViewModel { Username = username });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(AdminProfileViewModel model)
    {
        SetViewData();

        var currentUsername = await _adminService.GetUsernameAsync();
        if (currentUsername is null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        model.Username = currentUsername;

        if (!ModelState.IsValid)
        {
            ClearSecrets(model);
            return View(model);
        }

        var result = await _adminService.ChangeCredentialsAsync(
            Admin.SingletonId,
            model.CurrentPassword,
            model.NewUsername,
            model.NewPassword);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Profile could not be updated.");
            ClearSecrets(model);
            return View(model);
        }

        // Refresh the cookie claims so the displayed username, role and identifier stay in sync.
        var claims = new List<System.Security.Claims.Claim>
        {
            new(System.Security.Claims.ClaimTypes.NameIdentifier,
                Admin.SingletonId.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new(System.Security.Claims.ClaimTypes.Name, result.Username!),
            new(System.Security.Claims.ClaimTypes.Role, AppRoles.Admin)
        };
        var identity = new System.Security.Claims.ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme,
            System.Security.Claims.ClaimTypes.Name,
            System.Security.Claims.ClaimTypes.Role);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new System.Security.Claims.ClaimsPrincipal(identity));

        TempData["Success"] = "Administrator profile updated.";
        return RedirectToAction(nameof(Profile));
    }

    private async Task<SettingsViewModel> BuildSettingsModelAsync()
    {
        var settings = await _settingsService.GetAsync();
        return new SettingsViewModel
        {
            InstitutionName = settings.InstitutionName,
            InstitutionAddress = settings.InstitutionAddress,
            ContactInformation = settings.ContactInformation,
            AttendanceThreshold = settings.AttendanceThreshold,
            CompactTables = settings.CompactTables
        };
    }

    private void SetViewData()
    {
        ViewData["SectionKicker"] = "System";
        ViewData["SectionTitle"] = ControllerContext.RouteData.Values["action"]?.ToString() == "Profile"
            ? "Admin Profile"
            : "Settings";
    }

    private static void ClearSecrets(AdminProfileViewModel model)
    {
        model.CurrentPassword = string.Empty;
        model.NewPassword = string.Empty;
        model.ConfirmNewPassword = string.Empty;
    }
}
