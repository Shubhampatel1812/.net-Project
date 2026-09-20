namespace StudentAttendanceTracker.Models;

/// <summary>
/// Persistent settings for the single-computer installation. One singleton row is stored.
/// </summary>
public class ApplicationSetting
{
    public const int SingletonId = 1;
    public const int DefaultAttendanceThreshold = 75;
    public const string DefaultInstitutionName = "Your Institution";

    public int Id { get; set; } = SingletonId;

    public string InstitutionName { get; set; } = DefaultInstitutionName;

    public string? InstitutionAddress { get; set; }

    public string? ContactInformation { get; set; }

    public int AttendanceThreshold { get; set; } = DefaultAttendanceThreshold;

    /// <summary>
    /// Optional display preference that tightens table spacing for large reports.
    /// </summary>
    public bool CompactTables { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
