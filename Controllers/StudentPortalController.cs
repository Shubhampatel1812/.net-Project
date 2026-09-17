using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.Services;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Controllers;

/// <summary>
/// Student-only portal. Every query is keyed by the authenticated account's linked
/// StudentId from the server-side account record; request values are never used.
/// </summary>
[Authorize(Roles = AppRoles.Student)]
public class StudentPortalController : Controller
{
    private readonly IStudentPortalService _portalService;

    public StudentPortalController(IStudentPortalService portalService)
    {
        _portalService = portalService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await GetPortalAsync();
        if (model is null)
        {
            return await SignOutAndRedirectAsync();
        }

        ViewData["SectionKicker"] = "Student Portal";
        ViewData["SectionTitle"] = "My Dashboard";
        return View(model);
    }

    public async Task<IActionResult> Attendance(DateOnly? date = null)
    {
        var model = await GetPortalAsync(date);
        if (model is null)
        {
            return await SignOutAndRedirectAsync();
        }

        ViewData["SectionKicker"] = "Student Portal";
        ViewData["SectionTitle"] = "My Attendance";
        return View(model);
    }

    public async Task<IActionResult> Profile()
    {
        var model = await GetPortalAsync();
        if (model is null)
        {
            return await SignOutAndRedirectAsync();
        }

        ViewData["SectionKicker"] = "Student Portal";
        ViewData["SectionTitle"] = "My Profile";
        return View(model);
    }

    private async Task<StudentPortalViewModel?> GetPortalAsync(DateOnly? date = null)
    {
        // NameIdentifier is the authenticated StudentAccount id. The service reloads the
        // account and derives the linked StudentId from the database on every request.
        var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(idClaim, out var accountId))
        {
            return null;
        }

        return await _portalService.GetPortalAsync(accountId, date);
    }

    private async Task<IActionResult> SignOutAndRedirectAsync()
    {
        TempData["Error"] = "Your student account is no longer available. Please sign in again.";
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }
}
