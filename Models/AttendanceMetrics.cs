using System.Globalization;

namespace StudentAttendanceTracker.Models;

/// <summary>
/// Shared attendance calculations used by detail and report views.
/// Excused records are reported separately and excluded from the percentage denominator.
/// </summary>
public static class AttendanceMetrics
{
    public const double DefaultLowAttendanceThreshold = 75;

    /// <summary>
    /// Number of records included in the attendance percentage.
    /// </summary>
    public static int CountedRecords(int present, int absent, int late) => present + absent + late;

    /// <summary>
    /// (Present + Late) / (Present + Absent + Late) * 100, or null when nothing is countable.
    /// </summary>
    public static double? Percentage(int present, int absent, int late)
    {
        var counted = CountedRecords(present, absent, late);
        return counted == 0
            ? null
            : Math.Round((double)(present + late) / counted * 100, 1);
    }

    public static string Format(double? percentage) =>
        percentage.HasValue
            ? $"{percentage.Value.ToString("0.#", CultureInfo.InvariantCulture)}%"
            : "—";
}
