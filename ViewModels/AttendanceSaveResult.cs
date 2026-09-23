namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Outcome of a bulk attendance save operation.
/// </summary>
public class AttendanceSaveResult
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public int CreatedCount { get; init; }

    public int UpdatedCount { get; init; }

    public static AttendanceSaveResult Ok(int created, int updated) => new()
    {
        Success = true,
        CreatedCount = created,
        UpdatedCount = updated,
        Message = $"Attendance saved successfully. {created} new record(s) created, {updated} existing record(s) updated."
    };

    public static AttendanceSaveResult Fail(string message) => new()
    {
        Success = false,
        Message = message
    };
}
