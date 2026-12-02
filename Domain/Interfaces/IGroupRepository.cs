using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IGroupRepository
{
    Task<bool> AddGroupAsync(Groups group);
    Task<bool> UpdateGroupAsync(Groups group);
    Task<bool> DeleteGroupAsync(int groupId);
    Task<Groups?> GetGroupAsync(int groupId);
    Task<PagedResult<Groups>> GetGroupsAsync(GroupFilter filter);
    Task<bool> DeactivateGroupAsync(int groupId);
    Task<List<dynamic>> GetStudentsPerGroupAsync();
    Task<List<Groups>> GetEmptyGroupsAsync();
    Task<List<DateTime>> GetAllStartDatesAsync();
    Task<int> GetTotalGroupsCountAsync();
}
