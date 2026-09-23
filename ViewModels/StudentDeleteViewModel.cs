namespace StudentAttendanceTracker.ViewModels;

/// <summary>
/// Confirmation data for deleting a student.
/// </summary>
public class StudentDeleteViewModel
{
    public int Id { get; init; }

    public string StudentCode { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Students with a login account must have the account disabled instead of being deleted.
    /// </summary>
    public bool HasAccount { get; set; }
}
