using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Attendance roster, persistence and history operations.
/// </summary>
public interface IAttendanceService
{
    Task<AttendanceRosterViewModel> GetRosterAsync(AttendanceRosterViewModel model);

    Task<AttendanceSaveResult> SaveAsync(AttendanceSaveViewModel model);

    Task<PagedResult<AttendanceHistoryItemViewModel>> GetHistoryAsync(AttendanceHistoryViewModel filter);

    Task<StudentAttendanceDetailViewModel?> GetStudentDetailAsync(int studentId);
}
