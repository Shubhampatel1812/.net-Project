using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceTracker.Helpers;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.Services;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Controllers;

/// <summary>
/// Reports, analytics, filtered CSV exports and print-ready report views.
/// </summary>
[Authorize(Roles = AppRoles.Admin)]
public class ReportsController : Controller
{
    private readonly IReportService _reportService;
    private readonly IStudentService _studentService;

    public ReportsController(IReportService reportService, IStudentService studentService)
    {
        _reportService = reportService;
        _studentService = studentService;
    }

    public async Task<IActionResult> Index(ReportFilterViewModel filter)
    {
        if (!filter.IsValidDateRange)
        {
            ModelState.AddModelError(nameof(filter.EndDate), "End date must be on or after the start date.");
        }

        var model = await _reportService.GetReportsAsync(filter);
        await PopulateFilterOptionsAsync(model.Filter);
        SetViewData();

        return View(model);
    }

    public async Task<IActionResult> ClassDetail(string className, string section, ReportFilterViewModel filter)
    {
        if (!filter.IsValidDateRange)
        {
            TempData["Error"] = "End date must be on or after the start date.";
            return RedirectToAction(nameof(Index), RouteValues(filter));
        }

        filter.ClassName = className;
        filter.Section = section;

        var model = await _reportService.GetClassDetailAsync(filter, className, section);
        if (model is null)
        {
            TempData["Error"] = "The selected class report is no longer available.";
            return RedirectToAction(nameof(Index), RouteValues(filter));
        }

        await PopulateFilterOptionsAsync(model.Filter);
        SetViewData();
        return View(model);
    }

    [HttpGet("Reports/Export/Students")]
    public async Task<IActionResult> ExportStudents(ReportFilterViewModel filter)
    {
        if (!filter.IsValidDateRange)
        {
            TempData["Error"] = "End date must be on or after the start date.";
            return RedirectToAction(nameof(Index), RouteValues(filter));
        }

        var rows = await _reportService.GetStudentRowsForExportAsync(filter);
        var bytes = ReportCsvBuilder.BuildStudents(rows, filter);

        return File(bytes, "text/csv; charset=utf-8", $"student-attendance-report-{DateTime.Today:yyyyMMdd}.csv");
    }

    [HttpGet("Reports/Export/Classes")]
    public async Task<IActionResult> ExportClasses(ReportFilterViewModel filter)
    {
        if (!filter.IsValidDateRange)
        {
            TempData["Error"] = "End date must be on or after the start date.";
            return RedirectToAction(nameof(Index), RouteValues(filter));
        }

        var rows = await _reportService.GetClassRowsForExportAsync(filter);
        var bytes = ReportCsvBuilder.BuildClasses(rows, filter);

        return File(bytes, "text/csv; charset=utf-8", $"class-attendance-report-{DateTime.Today:yyyyMMdd}.csv");
    }

    private async Task PopulateFilterOptionsAsync(ReportFilterViewModel filter)
    {
        filter.Classes = await _studentService.GetClassesAsync();
        filter.Sections = await _studentService.GetSectionsAsync();
    }

    private void SetViewData()
    {
        ViewData["SectionKicker"] = "Reports & Analytics";
        ViewData["SectionTitle"] = "Reports";
    }

    private static object RouteValues(ReportFilterViewModel filter) => new
    {
        filter.StartDate,
        filter.EndDate,
        filter.ClassName,
        filter.Section,
        filter.Search
    };
}
