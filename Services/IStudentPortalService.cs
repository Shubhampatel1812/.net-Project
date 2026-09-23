using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Read-only data for the authenticated student's own portal.
/// The student identifier is always taken from the server-side account record.
/// </summary>
public interface IStudentPortalService
{
    Task<StudentPortalViewModel?> GetPortalAsync(int accountId, DateOnly? date = null);
}
