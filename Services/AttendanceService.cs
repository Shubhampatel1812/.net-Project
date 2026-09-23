using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// EF Core backed implementation of <see cref="IAttendanceService"/>.
/// </summary>
public class AttendanceService(ApplicationDbContext context) : IAttendanceService
{
    private const int DefaultPageSize = 10;
    private const int MaximumPageSize = 100;
    private const int MaximumRemarksLength = 500;

    public async Task<AttendanceRosterViewModel> GetRosterAsync(AttendanceRosterViewModel model)
    {
        model.Students = new List<AttendanceRosterItemViewModel>();
        model.RosterLoaded = false;

        if (string.IsNullOrWhiteSpace(model.ClassName) || string.IsNullOrWhiteSpace(model.Section))
        {
            return model;
        }

        var date = model.Date;
        var className = model.ClassName.Trim();
        var section = model.Section.Trim();

        var roster = await context.Students.AsNoTracking()
            .Where(student => student.IsActive &&
                              student.ClassName == className &&
                              student.Section == section)
            .OrderBy(student => student.StudentCode)
            .Select(student => new
            {
                student.Id,
                student.StudentCode,
                FullName = student.FirstName + " " + student.LastName,
                student.ClassName,
                student.Section
            })
            .ToListAsync();

        var studentIds = roster.Select(student => student.Id).ToList();

        // Load existing entries first so the form never silently overwrites attendance.
        var existing = studentIds.Count == 0
            ? new Dictionary<int, AttendanceRecord>()
            : await context.AttendanceRecords.AsNoTracking()
                .Where(record => record.Date == date && studentIds.Contains(record.StudentId))
                .ToDictionaryAsync(record => record.StudentId);

        model.Students = roster.Select(student =>
        {
            var hasRecord = existing.TryGetValue(student.Id, out var record);
            return new AttendanceRosterItemViewModel
            {
                StudentId = student.Id,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                ClassName = student.ClassName,
                Section = student.Section,
                Status = hasRecord ? record!.Status : null,
                Remarks = hasRecord ? record!.Remarks : null,
                HasExistingRecord = hasRecord
            };
        }).ToList();

        model.RosterLoaded = true;
        return model;
    }

    public async Task<AttendanceSaveResult> SaveAsync(AttendanceSaveViewModel model)
    {
        if (model.Date is null)
        {
            return AttendanceSaveResult.Fail("A valid attendance date is required.");
        }

        var date = model.Date.Value;
        var className = model.ClassName.Trim();
        var section = model.Section.Trim();

        // The same student must not be submitted twice in one request.
        var entries = model.Entries
            .GroupBy(entry => entry.StudentId)
            .Select(group => group.First())
            .ToList();

        if (entries.Count == 0)
        {
            return AttendanceSaveResult.Fail("No students were submitted.");
        }

        var studentIds = entries.Select(entry => entry.StudentId).ToList();

        var students = await context.Students
            .Where(student => studentIds.Contains(student.Id))
            .ToDictionaryAsync(student => student.Id);

        // Existing records are tracked so updates reuse the same row.
        var existingRecords = await context.AttendanceRecords
            .Where(record => record.Date == date && studentIds.Contains(record.StudentId))
            .ToDictionaryAsync(record => record.StudentId);

        foreach (var entry in entries)
        {
            if (!students.TryGetValue(entry.StudentId, out var student))
            {
                return AttendanceSaveResult.Fail($"Student ID {entry.StudentId} was not found. No changes were made.");
            }

            if (!string.Equals(student.ClassName, className, StringComparison.Ordinal) ||
                !string.Equals(student.Section, section, StringComparison.Ordinal))
            {
                return AttendanceSaveResult.Fail(
                    $"{student.StudentCode} does not belong to class {className}, section {section}. No changes were made.");
            }

            if (!student.IsActive && !existingRecords.ContainsKey(entry.StudentId))
            {
                return AttendanceSaveResult.Fail(
                    $"{student.StudentCode} is inactive and cannot receive new attendance records.");
            }

            if (entry.Remarks?.Length > MaximumRemarksLength)
            {
                return AttendanceSaveResult.Fail($"Remarks for {student.StudentCode} cannot exceed {MaximumRemarksLength} characters.");
            }
        }

        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var created = 0;
            var updated = 0;

            foreach (var entry in entries)
            {
                if (existingRecords.TryGetValue(entry.StudentId, out var record))
                {
                    record.Status = entry.Status;
                    record.Remarks = NormalizeOptional(entry.Remarks);
                    updated++;
                }
                else
                {
                    context.AttendanceRecords.Add(new AttendanceRecord
                    {
                        StudentId = entry.StudentId,
                        Date = date,
                        Status = entry.Status,
                        Remarks = NormalizeOptional(entry.Remarks)
                    });
                    created++;
                }
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            return AttendanceSaveResult.Ok(created, updated);
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            return AttendanceSaveResult.Fail(
                "Attendance could not be saved because of a database error. No changes were made. Please try again.");
        }
    }

    public async Task<PagedResult<AttendanceHistoryItemViewModel>> GetHistoryAsync(AttendanceHistoryViewModel filter)
    {
        var query = context.AttendanceRecords.AsNoTracking().AsQueryable();

        if (filter.Date is DateOnly date)
        {
            query = query.Where(record => record.Date == date);
        }

        if (!string.IsNullOrWhiteSpace(filter.ClassName))
        {
            query = query.Where(record => record.Student.ClassName == filter.ClassName);
        }

        if (!string.IsNullOrWhiteSpace(filter.Section))
        {
            query = query.Where(record => record.Student.Section == filter.Section);
        }

        var search = filter.Search?.Trim();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(record =>
                record.Student.StudentCode.Contains(search) ||
                record.Student.FirstName.Contains(search) ||
                record.Student.LastName.Contains(search) ||
                (record.Student.FirstName + " " + record.Student.LastName).Contains(search));
        }

        var pageSize = filter.PageSize > 0 && filter.PageSize <= MaximumPageSize
            ? filter.PageSize
            : DefaultPageSize;
        var pageNumber = Math.Max(1, filter.PageNumber);
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(record => record.Date)
            .ThenBy(record => record.Student.LastName)
            .ThenBy(record => record.Student.FirstName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(record => new AttendanceHistoryItemViewModel
            {
                Id = record.Id,
                StudentId = record.StudentId,
                StudentCode = record.Student.StudentCode,
                FullName = record.Student.FirstName + " " + record.Student.LastName,
                ClassName = record.Student.ClassName,
                Section = record.Student.Section,
                Date = record.Date,
                Status = record.Status,
                Remarks = record.Remarks
            })
            .ToListAsync();

        return new PagedResult<AttendanceHistoryItemViewModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<StudentAttendanceDetailViewModel?> GetStudentDetailAsync(int studentId)
    {
        var student = await context.Students.AsNoTracking()
            .Where(candidate => candidate.Id == studentId)
            .Select(candidate => new
            {
                candidate.Id,
                candidate.StudentCode,
                FullName = candidate.FirstName + " " + candidate.LastName,
                candidate.ClassName,
                candidate.Section,
                candidate.IsActive
            })
            .FirstOrDefaultAsync();

        if (student is null)
        {
            return null;
        }

        var history = await context.AttendanceRecords.AsNoTracking()
            .Where(record => record.StudentId == studentId)
            .OrderByDescending(record => record.Date)
            .Select(record => new AttendanceHistoryItemViewModel
            {
                Id = record.Id,
                StudentId = record.StudentId,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                ClassName = student.ClassName,
                Section = student.Section,
                Date = record.Date,
                Status = record.Status,
                Remarks = record.Remarks
            })
            .ToListAsync();

        return new StudentAttendanceDetailViewModel
        {
            StudentId = student.Id,
            StudentCode = student.StudentCode,
            FullName = student.FullName,
            ClassName = student.ClassName,
            Section = student.Section,
            IsActive = student.IsActive,
            TotalRecords = history.Count,
            PresentCount = history.Count(item => item.Status == AttendanceStatus.Present),
            AbsentCount = history.Count(item => item.Status == AttendanceStatus.Absent),
            LateCount = history.Count(item => item.Status == AttendanceStatus.Late),
            ExcusedCount = history.Count(item => item.Status == AttendanceStatus.Excused),
            History = history
        };
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
