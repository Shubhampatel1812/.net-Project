using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Shared filter state for every report, export and print view.
/// </summary>
public class ReportFilterViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateOnly? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateOnly? EndDate { get; set; }

    [Display(Name = "Class")]
    public string? ClassName { get; set; }

    [Display(Name = "Section")]
    public string? Section { get; set; }

    /// <summary>
    /// Applies to the student-wise table, low-attendance list and student CSV export.
    /// </summary>
    [Display(Name = "Student search")]
    public string? Search { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public IReadOnlyList<string> Classes { get; set; } = new List<string>();

    public IReadOnlyList<string> Sections { get; set; } = new List<string>();

    public bool IsValidDateRange =>
        StartDate is null || EndDate is null || StartDate <= EndDate;

    public bool HasFilters =>
        StartDate is not null ||
        EndDate is not null ||
        !string.IsNullOrWhiteSpace(ClassName) ||
        !string.IsNullOrWhiteSpace(Section) ||
        !string.IsNullOrWhiteSpace(Search);

    public string PeriodLabel
    {
        get
        {
            if (StartDate is DateOnly start && EndDate is DateOnly end)
            {
                return $"{start:MMM d, yyyy} – {end:MMM d, yyyy}";
            }

            if (StartDate is DateOnly from)
            {
                return $"From {from:MMM d, yyyy}";
            }

            if (StartDate is null && EndDate is DateOnly until)
            {
                return $"Until {until:MMM d, yyyy}";
            }

            return "All recorded dates";
        }
    }
}
