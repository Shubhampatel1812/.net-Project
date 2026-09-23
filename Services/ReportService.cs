using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// EF Core backed report service. All queries aggregate in the database and only
/// projected summaries are materialized.
/// </summary>
public class ReportService : IReportService
{
    private const int DefaultPageSize = 10;
    private const int MaximumPageSize = 100;

    private readonly ApplicationDbContext _context;
    private readonly IApplicationSettingsService _settingsService;

    public ReportService(ApplicationDbContext context, IApplicationSettingsService settingsService)
    {
        _context = context;
        _settingsService = settingsService;
    }

    public async Task<ReportsViewModel> GetReportsAsync(ReportFilterViewModel filter)
    {
        var model = new ReportsViewModel { Filter = filter };
        model.LowAttendanceThreshold = (await _settingsService.GetAsync()).AttendanceThreshold;
        if (!filter.IsValidDateRange)
        {
            return model;
        }

        var scopedStudents = ApplyStudentScope(_context.Students.AsNoTracking(), filter);
        var scopedRecords = ApplyRecordScope(_context.AttendanceRecords.AsNoTracking(), filter);

        var totalActiveStudents = await scopedStudents.CountAsync();

        var statusCounts = await scopedRecords
            .GroupBy(record => record.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(row => row.Status, row => row.Count);

        model.Summary = BuildSummary(statusCounts, totalActiveStudents);
        model.Distribution = new StatusDistributionViewModel
        {
            TotalRecords = model.Summary.TotalRecords,
            PresentCount = model.Summary.PresentCount,
            AbsentCount = model.Summary.AbsentCount,
            LateCount = model.Summary.LateCount,
            ExcusedCount = model.Summary.ExcusedCount
        };

        model.Classes = await BuildClassRowsAsync(scopedRecords, filter);
        model.Students = await BuildStudentPageAsync(scopedStudents, scopedRecords, filter);
        model.LowAttendanceStudents = await BuildLowAttendanceAsync(
            scopedStudents, scopedRecords, filter, model.LowAttendanceThreshold);
        model.DailyTrend = await BuildDailyTrendAsync(scopedRecords);
        model.MonthlyTrend = await BuildMonthlyTrendAsync(scopedRecords);

        return model;
    }

    public async Task<ClassReportDetailViewModel?> GetClassDetailAsync(
        ReportFilterViewModel filter,
        string className,
        string section)
    {
        if (!filter.IsValidDateRange || string.IsNullOrWhiteSpace(className) || string.IsNullOrWhiteSpace(section))
        {
            return null;
        }

        var classFilter = WithClass(filter, className.Trim(), section.Trim());
        var scopedStudents = ApplyStudentScope(_context.Students.AsNoTracking(), classFilter);
        var scopedRecords = ApplyRecordScope(_context.AttendanceRecords.AsNoTracking(), classFilter);

        var classRows = await BuildClassRowsAsync(scopedRecords, classFilter);
        var summary = classRows.FirstOrDefault(row =>
            row.ClassName == classFilter.ClassName && row.Section == classFilter.Section);

        if (summary is null)
        {
            return null;
        }

        return new ClassReportDetailViewModel
        {
            Filter = classFilter,
            Summary = summary,
            Students = await BuildStudentPageAsync(scopedStudents, scopedRecords, classFilter),
            LowAttendanceThreshold = (await _settingsService.GetAsync()).AttendanceThreshold
        };
    }

    public async Task<IReadOnlyList<StudentReportRowViewModel>> GetStudentRowsForExportAsync(
        ReportFilterViewModel filter)
    {
        if (!filter.IsValidDateRange)
        {
            return new List<StudentReportRowViewModel>();
        }

        var scopedStudents = ApplyStudentScope(_context.Students.AsNoTracking(), filter);
        var scopedRecords = ApplyRecordScope(_context.AttendanceRecords.AsNoTracking(), filter);

        return await BuildStudentQuery(ApplyStudentSearch(scopedStudents, filter), scopedRecords)
            .OrderBy(row => row.ClassName)
            .ThenBy(row => row.Section)
            .ThenBy(row => row.FullName)
            .ThenBy(row => row.StudentCode)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClassReportRowViewModel>> GetClassRowsForExportAsync(
        ReportFilterViewModel filter) =>
        filter.IsValidDateRange
            ? await BuildClassRowsAsync(
                ApplyRecordScope(_context.AttendanceRecords.AsNoTracking(), filter),
                filter)
            : new List<ClassReportRowViewModel>();

    private IQueryable<Student> ApplyStudentScope(IQueryable<Student> query, ReportFilterViewModel filter)
    {
        query = query.Where(student => student.IsActive);

        var className = filter.ClassName?.Trim();
        if (!string.IsNullOrWhiteSpace(className))
        {
            query = query.Where(student => student.ClassName == className);
        }

        var section = filter.Section?.Trim();
        if (!string.IsNullOrWhiteSpace(section))
        {
            query = query.Where(student => student.Section == section);
        }

        return query;
    }

    private static IQueryable<Student> ApplyStudentSearch(IQueryable<Student> query, ReportFilterViewModel filter)
    {
        var search = filter.Search?.Trim();
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        return query.Where(student =>
            student.StudentCode.Contains(search) ||
            student.FirstName.Contains(search) ||
            student.LastName.Contains(search) ||
            (student.FirstName + " " + student.LastName).Contains(search));
    }

    private IQueryable<AttendanceRecord> ApplyRecordScope(
        IQueryable<AttendanceRecord> query,
        ReportFilterViewModel filter)
    {
        query = query.Where(record => record.Student.IsActive);

        if (filter.StartDate is DateOnly start)
        {
            query = query.Where(record => record.Date >= start);
        }

        if (filter.EndDate is DateOnly end)
        {
            query = query.Where(record => record.Date <= end);
        }

        var className = filter.ClassName?.Trim();
        if (!string.IsNullOrWhiteSpace(className))
        {
            query = query.Where(record => record.Student.ClassName == className);
        }

        var section = filter.Section?.Trim();
        if (!string.IsNullOrWhiteSpace(section))
        {
            query = query.Where(record => record.Student.Section == section);
        }

        return query;
    }

    private static ReportSummaryViewModel BuildSummary(
        IReadOnlyDictionary<AttendanceStatus, int> counts,
        int totalActiveStudents)
    {
        int Count(AttendanceStatus status) => counts.TryGetValue(status, out var count) ? count : 0;

        var present = Count(AttendanceStatus.Present);
        var absent = Count(AttendanceStatus.Absent);
        var late = Count(AttendanceStatus.Late);
        var excused = Count(AttendanceStatus.Excused);

        return new ReportSummaryViewModel
        {
            TotalActiveStudents = totalActiveStudents,
            TotalRecords = present + absent + late + excused,
            PresentCount = present,
            AbsentCount = absent,
            LateCount = late,
            ExcusedCount = excused
        };
    }

    private async Task<IReadOnlyList<ClassReportRowViewModel>> BuildClassRowsAsync(
        IQueryable<AttendanceRecord> scopedRecords,
        ReportFilterViewModel filter)
    {
        var classGroups = await ApplyStudentScope(_context.Students.AsNoTracking(), filter)
            .GroupBy(student => new { student.ClassName, student.Section })
            .Select(group => new
            {
                group.Key.ClassName,
                group.Key.Section,
                TotalStudents = group.Count()
            })
            .ToListAsync();

        var recordGroups = await scopedRecords
            .GroupBy(record => new { ClassName = record.Student.ClassName, Section = record.Student.Section })
            .Select(group => new
            {
                group.Key.ClassName,
                group.Key.Section,
                TotalRecords = group.Count(),
                PresentCount = group.Count(record => record.Status == AttendanceStatus.Present),
                AbsentCount = group.Count(record => record.Status == AttendanceStatus.Absent),
                LateCount = group.Count(record => record.Status == AttendanceStatus.Late),
                ExcusedCount = group.Count(record => record.Status == AttendanceStatus.Excused)
            })
            .ToListAsync();

        var recordsByClass = recordGroups.ToDictionary(
            group => (group.ClassName, group.Section));

        return classGroups
            .Select(group =>
            {
                recordsByClass.TryGetValue((group.ClassName, group.Section), out var record);
                return new ClassReportRowViewModel
                {
                    ClassName = group.ClassName,
                    Section = group.Section,
                    TotalStudents = group.TotalStudents,
                    AttendanceRecords = record?.TotalRecords ?? 0,
                    PresentCount = record?.PresentCount ?? 0,
                    AbsentCount = record?.AbsentCount ?? 0,
                    LateCount = record?.LateCount ?? 0,
                    ExcusedCount = record?.ExcusedCount ?? 0
                };
            })
            .OrderBy(row => row.ClassName)
            .ThenBy(row => row.Section)
            .ToList();
    }

    private static IQueryable<StudentReportRowViewModel> BuildStudentQuery(
        IQueryable<Student> students,
        IQueryable<AttendanceRecord> scopedRecords) =>
        students.Select(student => new StudentReportRowViewModel
        {
            StudentId = student.Id,
            StudentCode = student.StudentCode,
            FullName = student.FirstName + " " + student.LastName,
            ClassName = student.ClassName,
            Section = student.Section,
            TotalRecords = scopedRecords.Count(record => record.StudentId == student.Id),
            PresentCount = scopedRecords.Count(record =>
                record.StudentId == student.Id && record.Status == AttendanceStatus.Present),
            AbsentCount = scopedRecords.Count(record =>
                record.StudentId == student.Id && record.Status == AttendanceStatus.Absent),
            LateCount = scopedRecords.Count(record =>
                record.StudentId == student.Id && record.Status == AttendanceStatus.Late),
            ExcusedCount = scopedRecords.Count(record =>
                record.StudentId == student.Id && record.Status == AttendanceStatus.Excused)
        });

    private async Task<PagedResult<StudentReportRowViewModel>> BuildStudentPageAsync(
        IQueryable<Student> scopedStudents,
        IQueryable<AttendanceRecord> scopedRecords,
        ReportFilterViewModel filter)
    {
        var searchedStudents = ApplyStudentSearch(scopedStudents, filter);
        var totalCount = await searchedStudents.CountAsync();

        var pageSize = filter.PageSize > 0 && filter.PageSize <= MaximumPageSize
            ? filter.PageSize
            : DefaultPageSize;
        var pageNumber = Math.Max(1, filter.PageNumber);
        filter.PageNumber = pageNumber;
        filter.PageSize = pageSize;

        var items = await BuildStudentQuery(searchedStudents, scopedRecords)
            .OrderBy(row => row.FullName)
            .ThenBy(row => row.StudentCode)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<StudentReportRowViewModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    private async Task<IReadOnlyList<StudentReportRowViewModel>> BuildLowAttendanceAsync(
        IQueryable<Student> scopedStudents,
        IQueryable<AttendanceRecord> scopedRecords,
        ReportFilterViewModel filter,
        double threshold)
    {
        var rows = await BuildStudentQuery(ApplyStudentSearch(scopedStudents, filter), scopedRecords)
            .ToListAsync();

        return rows
            .Where(row => row.IsLowAttendance(threshold))
            .OrderBy(row => row.AttendancePercentage)
            .ThenBy(row => row.FullName)
            .ThenBy(row => row.StudentCode)
            .ToList();
    }

    private async Task<IReadOnlyList<TrendPointViewModel>> BuildDailyTrendAsync(
        IQueryable<AttendanceRecord> scopedRecords)
    {
        var aggregates = await scopedRecords
            .GroupBy(record => record.Date)
            .Select(group => new
            {
                Date = group.Key,
                TotalRecords = group.Count(),
                PresentCount = group.Count(record => record.Status == AttendanceStatus.Present),
                AbsentCount = group.Count(record => record.Status == AttendanceStatus.Absent),
                LateCount = group.Count(record => record.Status == AttendanceStatus.Late),
                ExcusedCount = group.Count(record => record.Status == AttendanceStatus.Excused)
            })
            .OrderBy(row => row.Date)
            .ToListAsync();

        return aggregates.Select(row => new TrendPointViewModel
        {
            Label = row.Date.ToString("MMM d"),
            Tooltip = row.Date.ToString("MMM d, yyyy"),
            TotalRecords = row.TotalRecords,
            PresentCount = row.PresentCount,
            AbsentCount = row.AbsentCount,
            LateCount = row.LateCount,
            ExcusedCount = row.ExcusedCount
        }).ToList();
    }

    private async Task<IReadOnlyList<TrendPointViewModel>> BuildMonthlyTrendAsync(
        IQueryable<AttendanceRecord> scopedRecords)
    {
        var aggregates = await scopedRecords
            .GroupBy(record => new { record.Date.Year, record.Date.Month })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                TotalRecords = group.Count(),
                PresentCount = group.Count(record => record.Status == AttendanceStatus.Present),
                AbsentCount = group.Count(record => record.Status == AttendanceStatus.Absent),
                LateCount = group.Count(record => record.Status == AttendanceStatus.Late),
                ExcusedCount = group.Count(record => record.Status == AttendanceStatus.Excused)
            })
            .OrderBy(row => row.Year)
            .ThenBy(row => row.Month)
            .ToListAsync();

        return aggregates.Select(row =>
        {
            var month = new DateOnly(row.Year, row.Month, 1);
            return new TrendPointViewModel
            {
                Label = month.ToString("MMM yyyy"),
                Tooltip = month.ToString("MMMM yyyy"),
                TotalRecords = row.TotalRecords,
                PresentCount = row.PresentCount,
                AbsentCount = row.AbsentCount,
                LateCount = row.LateCount,
                ExcusedCount = row.ExcusedCount
            };
        }).ToList();
    }

    private static ReportFilterViewModel WithClass(
        ReportFilterViewModel filter,
        string className,
        string section) =>
        new()
        {
            StartDate = filter.StartDate,
            EndDate = filter.EndDate,
            ClassName = className,
            Section = section,
            Search = filter.Search,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            Classes = filter.Classes,
            Sections = filter.Sections
        };
}
