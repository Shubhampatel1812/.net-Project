using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.Services;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Controllers;

/// <summary>
/// Student management: records, login accounts, password resets and account status.
/// </summary>
[Authorize(Roles = AppRoles.Admin)]
public class StudentsController : Controller
{
    private readonly IStudentService _studentService;
    private readonly IStudentAccountService _studentAccountService;

    public StudentsController(
        IStudentService studentService,
        IStudentAccountService studentAccountService)
    {
        _studentService = studentService;
        _studentAccountService = studentAccountService;
    }

    public async Task<IActionResult> Index(StudentListViewModel filter)
    {
        filter.Students = await _studentService.GetStudentsAsync(filter);
        filter.Classes = await _studentService.GetClassesAsync();
        filter.Sections = await _studentService.GetSectionsAsync();

        ViewData["SectionTitle"] = "Student Management";
        return View(filter);
    }

    public IActionResult Create()
    {
        ViewData["SectionTitle"] = "Student Management";
        return View(new StudentFormViewModel
        {
            EnrollmentDate = DateOnly.FromDateTime(DateTime.Today),
            IsActive = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        if (!await IsValidStudentAsync(model))
        {
            ViewData["SectionTitle"] = "Student Management";
            return View(model);
        }

        await _studentService.CreateAsync(model);
        TempData["Success"] = "Student added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _studentService.GetForEditAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["SectionTitle"] = "Student Management";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!await IsValidStudentAsync(model))
        {
            ViewData["SectionTitle"] = "Student Management";
            return View(model);
        }

        var updated = await _studentService.UpdateAsync(model);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = "Student details updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _studentService.GetForDeleteAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        model.HasAccount = await _studentAccountService.HasAccountAsync(id);
        ViewData["SectionTitle"] = "Student Management";
        return View(model);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _studentAccountService.HasAccountAsync(id))
        {
            TempData["Error"] =
                "This student has a login account. Disable the account from Student Accounts instead of deleting the student.";
            return RedirectToAction(nameof(Accounts));
        }

        var deleted = await _studentService.DeleteAsync(id);
        TempData[deleted ? "Success" : "Error"] = deleted
            ? "Student and associated attendance records deleted successfully."
            : "Student could not be found. No changes were made.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Accounts()
    {
        ViewData["SectionKicker"] = "Student Management";
        ViewData["SectionTitle"] = "Student Accounts";
        return View(await _studentAccountService.GetAccountsAsync());
    }

    public async Task<IActionResult> CreateAccount(int studentId)
    {
        var model = await _studentAccountService.GetCreateFormAsync(studentId);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["SectionKicker"] = "Student Management";
        ViewData["SectionTitle"] = "Create Student Account";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAccount(StudentAccountFormViewModel model)
    {
        ViewData["SectionKicker"] = "Student Management";
        ViewData["SectionTitle"] = "Create Student Account";

        if (await _studentAccountService.GetCreateFormAsync(model.StudentId) is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await RepopulateCreateFormAsync(model);
            return View(model);
        }

        var result = await _studentAccountService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The account could not be created.");
            ClearCreateSecrets(model);
            await RepopulateCreateFormAsync(model);
            return View(model);
        }

        TempData["Success"] = "Student login account created. The student can sign in with the supplied password.";
        return RedirectToAction(nameof(Accounts));
    }

    public async Task<IActionResult> ResetPassword(int accountId)
    {
        var model = await _studentAccountService.GetResetFormAsync(accountId);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["SectionKicker"] = "Student Management";
        ViewData["SectionTitle"] = "Reset Student Password";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(StudentPasswordResetViewModel model)
    {
        ViewData["SectionKicker"] = "Student Management";
        ViewData["SectionTitle"] = "Reset Student Password";

        if (await _studentAccountService.GetResetFormAsync(model.AccountId) is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await RepopulateResetFormAsync(model);
            return View(model);
        }

        var result = await _studentAccountService.ResetPasswordAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The password could not be reset.");
            ClearResetSecrets(model);
            await RepopulateResetFormAsync(model);
            return View(model);
        }

        TempData["Success"] = "Student password reset. The student can sign in with the new password.";
        return RedirectToAction(nameof(Accounts));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetAccountStatus(int accountId, bool isActive)
    {
        var result = await _studentAccountService.SetActiveAsync(accountId, isActive);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? isActive
                ? "Student account enabled."
                : "Student account disabled. The student record was kept."
            : result.Error ?? "The account status could not be changed.";

        return RedirectToAction(nameof(Accounts));
    }

    private async Task RepopulateCreateFormAsync(StudentAccountFormViewModel model)
    {
        var student = await _studentAccountService.GetCreateFormAsync(model.StudentId);
        if (student is not null)
        {
            model.StudentCode = student.StudentCode;
            model.StudentName = student.StudentName;
        }
    }

    private async Task RepopulateResetFormAsync(StudentPasswordResetViewModel model)
    {
        var account = await _studentAccountService.GetResetFormAsync(model.AccountId);
        if (account is not null)
        {
            model.Username = account.Username;
            model.StudentName = account.StudentName;
        }
    }

    private async Task<bool> IsValidStudentAsync(StudentFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return false;
        }

        if (model.EnrollmentDate is null)
        {
            ModelState.AddModelError(nameof(model.EnrollmentDate), "Enrollment date is required.");
            return false;
        }

        model.StudentCode = model.StudentCode.Trim();
        if (await _studentService.StudentCodeExistsAsync(model.StudentCode, model.Id > 0 ? model.Id : null))
        {
            ModelState.AddModelError(nameof(model.StudentCode), "A student with this code already exists.");
            return false;
        }

        return true;
    }

    private static void ClearCreateSecrets(StudentAccountFormViewModel model)
    {
        model.Password = string.Empty;
        model.ConfirmPassword = string.Empty;
    }

    private static void ClearResetSecrets(StudentPasswordResetViewModel model)
    {
        model.NewPassword = string.Empty;
        model.ConfirmNewPassword = string.Empty;
    }
}
