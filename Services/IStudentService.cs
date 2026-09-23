using StudentAttendanceTracker.ViewModels;

namespace StudentAttendanceTracker.Services;

/// <summary>
/// Student data operations used by the MVC controller.
/// </summary>
public interface IStudentService
{
    Task<PagedResult<StudentListItemViewModel>> GetStudentsAsync(StudentListViewModel filter);

    Task<IReadOnlyList<string>> GetClassesAsync();

    Task<IReadOnlyList<string>> GetSectionsAsync();

    Task<StudentFormViewModel?> GetForEditAsync(int id);

    Task<StudentDeleteViewModel?> GetForDeleteAsync(int id);

    Task<bool> StudentCodeExistsAsync(string studentCode, int? excludeId = null);

    Task<int> CreateAsync(StudentFormViewModel model);

    Task<bool> UpdateAsync(StudentFormViewModel model);

    Task<bool> DeleteAsync(int id);
}
