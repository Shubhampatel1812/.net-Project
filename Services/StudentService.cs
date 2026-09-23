using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// EF Core backed implementation of <see cref="IStudentService"/>.
/// </summary>
public class StudentService(ApplicationDbContext context) : IStudentService
{
    private const int DefaultPageSize = 10;
    private const int MaximumPageSize = 100;

    public async Task<PagedResult<StudentListItemViewModel>> GetStudentsAsync(StudentListViewModel filter)
    {
        var query = context.Students.AsNoTracking();

        var search = filter.Search?.Trim();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(student =>
                student.StudentCode.Contains(search) ||
                student.FirstName.Contains(search) ||
                student.LastName.Contains(search) ||
                (student.FirstName + " " + student.LastName).Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(filter.ClassName))
        {
            query = query.Where(student => student.ClassName == filter.ClassName);
        }

        if (!string.IsNullOrWhiteSpace(filter.Section))
        {
            query = query.Where(student => student.Section == filter.Section);
        }

        if (string.Equals(filter.Status, "active", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(student => student.IsActive);
        }
        else if (string.Equals(filter.Status, "inactive", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(student => !student.IsActive);
        }

        var pageSize = filter.PageSize > 0 && filter.PageSize <= MaximumPageSize
            ? filter.PageSize
            : DefaultPageSize;
        var pageNumber = Math.Max(1, filter.PageNumber);
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(student => student.LastName)
            .ThenBy(student => student.FirstName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(student => new StudentListItemViewModel
            {
                Id = student.Id,
                StudentCode = student.StudentCode,
                FullName = student.FirstName + " " + student.LastName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                ClassName = student.ClassName,
                Section = student.Section,
                EnrollmentDate = student.EnrollmentDate,
                IsActive = student.IsActive
            })
            .ToListAsync();

        return new PagedResult<StudentListItemViewModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<IReadOnlyList<string>> GetClassesAsync() =>
        await context.Students.AsNoTracking()
            .Select(student => student.ClassName)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync();

    public async Task<IReadOnlyList<string>> GetSectionsAsync() =>
        await context.Students.AsNoTracking()
            .Select(student => student.Section)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync();

    public async Task<StudentFormViewModel?> GetForEditAsync(int id) =>
        await context.Students.AsNoTracking()
            .Where(student => student.Id == id)
            .Select(student => new StudentFormViewModel
            {
                Id = student.Id,
                StudentCode = student.StudentCode,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                ClassName = student.ClassName,
                Section = student.Section,
                EnrollmentDate = student.EnrollmentDate,
                IsActive = student.IsActive
            })
            .FirstOrDefaultAsync();

    public async Task<StudentDeleteViewModel?> GetForDeleteAsync(int id) =>
        await context.Students.AsNoTracking()
            .Where(student => student.Id == id)
            .Select(student => new StudentDeleteViewModel
            {
                Id = student.Id,
                StudentCode = student.StudentCode,
                FullName = student.FirstName + " " + student.LastName
            })
            .FirstOrDefaultAsync();

    public async Task<bool> StudentCodeExistsAsync(string studentCode, int? excludeId = null)
    {
        var code = studentCode.Trim();
        return await context.Students.AsNoTracking()
            .AnyAsync(student => student.StudentCode == code && student.Id != (excludeId ?? 0));
    }

    public async Task<int> CreateAsync(StudentFormViewModel model)
    {
        var student = new Student
        {
            StudentCode = model.StudentCode.Trim(),
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Email = NormalizeOptional(model.Email),
            PhoneNumber = NormalizeOptional(model.PhoneNumber),
            ClassName = model.ClassName.Trim(),
            Section = model.Section.Trim(),
            EnrollmentDate = model.EnrollmentDate!.Value,
            IsActive = model.IsActive
        };

        context.Students.Add(student);
        await context.SaveChangesAsync();
        return student.Id;
    }

    public async Task<bool> UpdateAsync(StudentFormViewModel model)
    {
        var student = await context.Students.FindAsync(model.Id);
        if (student is null)
        {
            return false;
        }

        // Id, CreatedAt and attendance records are intentionally left untouched.
        student.StudentCode = model.StudentCode.Trim();
        student.FirstName = model.FirstName.Trim();
        student.LastName = model.LastName.Trim();
        student.Email = NormalizeOptional(model.Email);
        student.PhoneNumber = NormalizeOptional(model.PhoneNumber);
        student.ClassName = model.ClassName.Trim();
        student.Section = model.Section.Trim();
        student.EnrollmentDate = model.EnrollmentDate!.Value;
        student.IsActive = model.IsActive;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await context.Students.FindAsync(id);
        if (student is null)
        {
            return false;
        }

        // Related attendance records are removed by the configured ON DELETE CASCADE.
        context.Students.Remove(student);
        await context.SaveChangesAsync();
        return true;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
