using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IMentorRepository
{
    Task<bool> AddMentorAsync(Mentors mentor);
    Task<bool> UpdateMentorAsync(Mentors mentor);
    Task<bool> DeleteMentorAsync(int mentorId);
    Task<Mentors?> GetMentorAsync(int mentorId);
    Task<PagedResult<Mentors>> GetMentorsAsync(MentorFilter filter);
    Task<bool> DeactivateMentorAsync(int mentorId);
    Task<dynamic?> GetMentorWithMostStudentsAsync();
    Task<List<dynamic>> GetMentorsWithMultipleCoursesAsync();
    Task<int> GetTotalMentorsCountAsync();

}