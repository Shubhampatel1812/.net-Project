namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Status mix for the selected report scope.
/// </summary>
public class StatusDistributionViewModel
{
    public int TotalRecords { get; init; }

    public int PresentCount { get; init; }

    public int AbsentCount { get; init; }

    public int LateCount { get; init; }

    public int ExcusedCount { get; init; }

    public double PresentShare => Share(PresentCount);

    public double AbsentShare => Share(AbsentCount);

    public double LateShare => Share(LateCount);

    public double ExcusedShare => Share(ExcusedCount);

    private double Share(int count) =>
        TotalRecords == 0 ? 0 : Math.Round((double)count / TotalRecords * 100, 1);
}
