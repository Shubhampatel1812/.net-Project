namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Search, filter and paging state for the student listing page.
/// </summary>
public class StudentListViewModel
{
    public string? Search { get; set; }

    public string? ClassName { get; set; }

    public string? Section { get; set; }

    public string? Status { get; set; } = "all";

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public PagedResult<StudentListItemViewModel> Students { get; set; } = new();

    public IReadOnlyList<string> Classes { get; set; } = new List<string>();

    public IReadOnlyList<string> Sections { get; set; } = new List<string>();

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) ||
        !string.IsNullOrWhiteSpace(ClassName) ||
        !string.IsNullOrWhiteSpace(Section) ||
        !string.Equals(Status, "all", StringComparison.OrdinalIgnoreCase);
}
