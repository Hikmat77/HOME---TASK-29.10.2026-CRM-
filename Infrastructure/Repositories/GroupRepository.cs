using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GroupRepository(AppDbContext appDbContext) : IGroupRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddGroupAsync(Groups group)
    {
        if (!await _context.Courses.AnyAsync(x => x.CourseId == group.CourseId && x.IsActive) ||
            !await _context.Mentors.AnyAsync(x => x.MentorId == group.MentorId && x.IsActive))
            return false;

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

    public async Task<Groups?> GetGroupAsync(int groupId)
    {
        return await _context.Groups.AsNoTracking()
            .FirstOrDefaultAsync(x => x.GroupId == groupId && x.IsActive);
    }

    public async Task<PagedResult<Groups>> GetGroupsAsync(GroupFilter filter)
    {
        var query = _context.Groups.AsNoTracking()
            .Where(x => x.Course.IsActive && x.Mentor.IsActive && x.IsActive == (filter.IsActive ?? true));
        if (!string.IsNullOrWhiteSpace(filter.GroupName))
        {
            var value = filter.GroupName.Trim();
            query = query.Where(x => EF.Functions.ILike(x.GroupName, $"%{value}%"));
        }
        if (filter.CourseId.HasValue) query = query.Where(x => x.CourseId == filter.CourseId.Value);
        if (filter.MentorId.HasValue) query = query.Where(x => x.MentorId == filter.MentorId.Value);

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.GroupId)
            .Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<Groups>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> DeactivateGroupAsync(int groupId)
    {
        var group = await _context.Groups.FirstOrDefaultAsync(x =>
            x.GroupId == groupId && x.IsActive && x.Course.IsActive && x.Mentor.IsActive);
        if (group is null) return false;
        group.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateGroupAsync(Groups group)
    {
        var existingGroup = await _context.Groups.FirstOrDefaultAsync(x =>
            x.GroupId == group.GroupId && x.IsActive && x.Course.IsActive && x.Mentor.IsActive);
        if (existingGroup is null)
        {
            return false;
        }
        if (!await _context.Courses.AnyAsync(x => x.CourseId == group.CourseId && x.IsActive) ||
            !await _context.Mentors.AnyAsync(x => x.MentorId == group.MentorId && x.IsActive))
            return false;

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
        var result = await _context.Groups.Where(g => g.IsActive && g.Course.IsActive && g.Mentor.IsActive)
            .Select(g => new
            {
                groupid = g.GroupId,
                groupname = g.GroupName,
                studentcount = g.StudentGroups.Count(sg => sg.IsActive && sg.Student.IsActive)
            })
            .OrderBy(x => x.groupid)
            .ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<List<Groups>> GetEmptyGroupsAsync()
    {
        return await _context.Groups
            .Where(g => g.IsActive && g.Course.IsActive && g.Mentor.IsActive &&
                !g.StudentGroups.Any(sg => sg.IsActive && sg.Student.IsActive))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<DateTime>> GetAllStartDatesAsync()
    {
        return await _context.Groups.Where(g => g.IsActive && g.Course.IsActive && g.Mentor.IsActive)
            .Select(g => g.StartDate.ToDateTime(TimeOnly.MinValue))
            .Distinct()
            .OrderBy(date => date)
            .ToListAsync();
    }

    public async Task<int> GetTotalGroupsCountAsync()
    {
        return await _context.Groups.CountAsync(x => x.IsActive && x.Course.IsActive && x.Mentor.IsActive);
    }
}