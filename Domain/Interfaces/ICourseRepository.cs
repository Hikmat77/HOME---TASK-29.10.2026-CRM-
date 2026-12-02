using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface ICourseRepository
{
    Task<bool> AddCourseAsync(Courses course);
    Task<bool> UpdateCourseAsync(Courses course);
    Task<bool> DeleteCourseAsync(int courseId);
    Task<Courses?> GetCourseAsync(int courseId);
    Task<PagedResult<Courses>> GetCoursesAsync(CourseFilter filter);
    Task<bool> DeactivateCourseAsync(int courseId);
    Task<List<dynamic>> GetStudentsPerCourseAsync();
    Task<dynamic> GetMostPopularCourseAsync();
    Task<List<dynamic>> GetLeastPopularCoursesAsync();
    Task<List<dynamic>> GetTopThreeCoursesAsync();
    Task<int> GetTotalCoursesCountAsync();

}
