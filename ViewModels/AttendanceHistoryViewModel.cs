namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Search, filter and paging state for the attendance history page.
/// </summary>
public class AttendanceHistoryViewModel
{
    public DateOnly? Date { get; set; }

    public string? ClassName { get; set; }

    public string? Section { get; set; }

    public string? Search { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public PagedResult<AttendanceHistoryItemViewModel> Records { get; set; } = new();

    public IReadOnlyList<string> Classes { get; set; } = new List<string>();

    public IReadOnlyList<string> Sections { get; set; } = new List<string>();

    public bool HasFilters => Date is not null ||
        !string.IsNullOrWhiteSpace(ClassName) ||
        !string.IsNullOrWhiteSpace(Section) ||
        !string.IsNullOrWhiteSpace(Search);
}
