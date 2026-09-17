using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.Services;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Controllers;

/// <summary>
/// Daily attendance marking, history and per-student attendance details.
/// </summary>
[Authorize(Roles = AppRoles.Admin)]
public class AttendanceController : Controller
{
    private readonly IAttendanceService _attendanceService;
    private readonly IStudentService _studentService;

    public AttendanceController(IAttendanceService attendanceService, IStudentService studentService)
    {
        _attendanceService = attendanceService;
        _studentService = studentService;
    }

    public async Task<IActionResult> Index(DateOnly? date, string? className, string? section)
    {
        var model = await BuildRosterAsync(
            date ?? DateOnly.FromDateTime(DateTime.Today),
            className,
            section);

        ViewData["SectionKicker"] = "Attendance Management";
        ViewData["SectionTitle"] = "Attendance Management";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AttendanceSaveViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please correct the highlighted attendance errors.";
            ViewData["SectionKicker"] = "Attendance Management";
            ViewData["SectionTitle"] = "Attendance Management";
            return View("Index", await BuildRosterAsync(
                model.Date ?? DateOnly.FromDateTime(DateTime.Today),
                model.ClassName,
                model.Section));
        }

        var result = await _attendanceService.SaveAsync(model);
        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return RedirectToAction(nameof(Index), new
        {
            date = model.Date,
            className = model.ClassName,
            section = model.Section
        });
    }

    public async Task<IActionResult> History(AttendanceHistoryViewModel filter)
    {
        filter.Records = await _attendanceService.GetHistoryAsync(filter);
        filter.Classes = await _studentService.GetClassesAsync();
        filter.Sections = await _studentService.GetSectionsAsync();

        ViewData["SectionKicker"] = "Attendance Management";
        ViewData["SectionTitle"] = "Attendance History";
        return View(filter);
    }

    [HttpGet("Attendance/Student/{studentId:int}")]
    public async Task<IActionResult> Student(int studentId)
    {
        var model = await _attendanceService.GetStudentDetailAsync(studentId);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["SectionKicker"] = "Attendance Management";
        ViewData["SectionTitle"] = "Student Attendance";
        return View(model);
    }

    private async Task<AttendanceRosterViewModel> BuildRosterAsync(
        DateOnly date,
        string? className,
        string? section)
    {
        var model = new AttendanceRosterViewModel
        {
            Date = date,
            ClassName = className,
            Section = section,
            Classes = await _studentService.GetClassesAsync(),
            Sections = await _studentService.GetSectionsAsync()
        };

        await _attendanceService.GetRosterAsync(model);
        return model;
    }
}
