using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <inheritdoc />
public class StudentPortalService : IStudentPortalService
{
    private readonly ApplicationDbContext _context;
    private readonly IApplicationSettingsService _settingsService;

    public StudentPortalService(
        ApplicationDbContext context,
        IApplicationSettingsService settingsService)
    {
        _context = context;
        _settingsService = settingsService;
    }

    public async Task<StudentPortalViewModel?> GetPortalAsync(int accountId, DateOnly? date = null)
    {
        // accountId is the server-side authenticated account identifier. No request-supplied
        // student identifier is ever used to select the records returned here.
        var account = await _context.StudentAccounts
            .AsNoTracking()
            .Include(candidate => candidate.Student)
            .SingleOrDefaultAsync(candidate =>
                candidate.Id == accountId && candidate.IsActive);

        var student = account?.Student;
        if (student is null || !student.IsActive)
        {
            return null;
        }

        var records = await _context.AttendanceRecords
            .AsNoTracking()
            .Where(record => record.StudentId == student.Id)
            .OrderByDescending(record => record.Date)
            .ThenByDescending(record => record.Id)
            .ToListAsync();

        var summaryRecords = records;
        var historyRecords = date.HasValue
            ? records.Where(record => record.Date == date.Value).ToList()
            : records;

        var present = summaryRecords.Count(record => record.Status == AttendanceStatus.Present);
        var absent = summaryRecords.Count(record => record.Status == AttendanceStatus.Absent);
        var late = summaryRecords.Count(record => record.Status == AttendanceStatus.Late);
        var excused = summaryRecords.Count(record => record.Status == AttendanceStatus.Excused);
        var threshold = (await _settingsService.GetAsync()).AttendanceThreshold;

        return new StudentPortalViewModel
        {
            StudentId = student.Id,
            Username = account!.Username,
            FullName = student.FirstName + " " + student.LastName,
            FirstName = student.FirstName,
            LastName = student.LastName,
            StudentCode = student.StudentCode,
            ClassName = student.ClassName,
            Section = student.Section,
            EnrollmentDate = student.EnrollmentDate,
            Email = student.Email,
            PhoneNumber = student.PhoneNumber,
            TotalRecords = summaryRecords.Count,
            PresentCount = present,
            AbsentCount = absent,
            LateCount = late,
            ExcusedCount = excused,
            AttendanceThreshold = threshold,
            SelectedDate = date,
            History = historyRecords.Select(record => new AttendanceHistoryItemViewModel
            {
                Id = record.Id,
                StudentId = record.StudentId,
                StudentCode = student.StudentCode,
                FullName = student.FirstName + " " + student.LastName,
                ClassName = student.ClassName,
                Section = student.Section,
                Date = record.Date,
                Status = record.Status,
                Remarks = record.Remarks
            }).ToList()
        };
    }
}
