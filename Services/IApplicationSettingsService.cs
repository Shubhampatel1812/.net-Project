using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Read and update the persistent singleton application settings row.
/// </summary>
public interface IApplicationSettingsService
{
    Task<ApplicationSetting> GetAsync();

    Task UpdateAsync(SettingsViewModel model);
}
