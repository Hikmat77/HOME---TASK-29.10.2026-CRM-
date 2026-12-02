using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IStudentGroupRepository
{
    Task<bool> AddStudentGroupAsync(StudentGroups studentGroup);
    Task<bool> UpdateStudentGroupAsync(StudentGroups studentGroup);
    Task<bool> DeleteStudentGroupAsync(int studentGroupId);
    Task<StudentGroups?> GetStudentGroupAsync(int studentGroupId);
    Task<PagedResult<StudentGroups>> GetStudentGroupsAsync(StudentGroupFilter filter);
    Task<bool> DeactivateStudentGroupAsync(int studentGroupId);
}
