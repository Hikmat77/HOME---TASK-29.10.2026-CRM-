using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GroupRepository(AppDbContext appDbContext) : IGroupRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddGroupAsync(Groups group)
    {
        _context.Groups.Add(group);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteGroupAsync(int groupId)
    {
        var group = await _context.Groups.FirstOrDefaultAsync(x => x.GroupId == groupId);
        if (group is null)
        {
            return false;
        }

        _context.Groups.Remove(group);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<Groups> GetGroupAsync(int groupId)
    {
        var result = await _context.Groups.FirstOrDefaultAsync(x => x.GroupId == groupId);
        return result ?? new Groups();
    }

    public async Task<List<Groups>> GetGroupsAsync()
    {
        return await _context.Groups.AsNoTracking().ToListAsync();
    }

    public async Task<bool> UpdateGroupAsync(Groups group)
    {
        var existingGroup = await _context.Groups.FirstOrDefaultAsync(x => x.GroupId == group.GroupId);
        if (existingGroup is null)
        {
            return false;
        }

        existingGroup.GroupName = group.GroupName;
        existingGroup.CourseId = group.CourseId;
        existingGroup.MentorId = group.MentorId;
        existingGroup.StartDate = group.StartDate;
        existingGroup.EndDate = group.EndDate;

        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<List<dynamic>> GetStudentsPerGroupAsync()
    {
        var result = await (
            from g in _context.Groups
            join sg in _context.StudentGroups on g.GroupId equals sg.GroupId into groupStudents
            from sg in groupStudents.DefaultIfEmpty()
            group sg by new { g.GroupId, g.GroupName } into grouped
            orderby grouped.Key.GroupId
            select new
            {
                grouped.Key.GroupId,
                grouped.Key.GroupName,
                StudentCount = grouped.Count(x => x != null)
            }
        ).ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<List<Groups>> GetEmptyGroupsAsync()
    {
        return await _context.Groups
            .Where(g => !_context.StudentGroups.Any(sg => sg.GroupId == g.GroupId))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<DateTime>> GetAllStartDatesAsync()
    {
        return await _context.Groups
            .Select(g => g.StartDate.ToDateTime(TimeOnly.MinValue))
            .Distinct()
            .OrderBy(date => date)
            .ToListAsync();
    }

    public async Task<int> GetTotalGroupsCountAsync()
    {
        return await _context.Groups.CountAsync();
    }
}