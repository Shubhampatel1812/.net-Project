using Microsoft.EntityFrameworkCore;
using StudentAttendanceTracker.Data;
using StudentAttendanceTracker.Models;
using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// SQLite-backed application settings. The migration seeds the singleton row; the fallback
/// keeps a fresh database usable even if that seed is removed.
/// </summary>
public class ApplicationSettingsService : IApplicationSettingsService
{
    private readonly ApplicationDbContext _context;

    public ApplicationSettingsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationSetting> GetAsync()
    {
        var settings = await _context.ApplicationSettings
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == ApplicationSetting.SingletonId);

        if (settings is not null)
        {
            return settings;
        }

        settings = new ApplicationSetting
        {
            Id = ApplicationSetting.SingletonId,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        _context.ApplicationSettings.Add(settings);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            settings = await _context.ApplicationSettings
                .AsNoTracking()
                .SingleAsync(item => item.Id == ApplicationSetting.SingletonId);
        }

        return settings;
    }

    public async Task UpdateAsync(SettingsViewModel model)
    {
        var settings = await _context.ApplicationSettings
            .SingleOrDefaultAsync(item => item.Id == ApplicationSetting.SingletonId);

        if (settings is null)
        {
            settings = new ApplicationSetting { Id = ApplicationSetting.SingletonId };
            _context.ApplicationSettings.Add(settings);
        }

        settings.InstitutionName = model.InstitutionName.Trim();
        settings.InstitutionAddress = string.IsNullOrWhiteSpace(model.InstitutionAddress)
            ? null
            : model.InstitutionAddress.Trim();
        settings.ContactInformation = string.IsNullOrWhiteSpace(model.ContactInformation)
            ? null
            : model.ContactInformation.Trim();
        settings.AttendanceThreshold = model.AttendanceThreshold;
        settings.CompactTables = model.CompactTables;
        settings.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
    }
}
