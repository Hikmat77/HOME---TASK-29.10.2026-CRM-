using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IStudentRepository
{
    Task<bool> AddStudentAsync(Students student);
    Task<bool> UpdateStudentAsync(Students student);
    Task<bool> DeleteStudentAsync(int studentId);
    Task<Students?> GetStudentAsync(int studentId);
    Task<PagedResult<Students>> GetStudentsAsync(StudentFilter filter);
    Task<bool> DeactivateStudentAsync(int studentId);
    Task<List<dynamic>> GetStudentsWithGroupsAsync();
    Task<List<Students>> GetStudentsWithoutGroupsAsync();
    Task<List<Students>> GetDroppedOutStudentsAsync();
    Task<List<Students>> GetGraduatedStudentsAsync();
}