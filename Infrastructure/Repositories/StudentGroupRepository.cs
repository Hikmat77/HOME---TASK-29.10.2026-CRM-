using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentGroupRepository(AppDbContext appDbContext) : IStudentGroupRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddStudentGroupAsync(StudentGroups studentGroup)
    {
        if (!await _context.Students.AnyAsync(x => x.StudentID == studentGroup.StudentId && x.IsActive) ||
            !await _context.Groups.AnyAsync(x => x.GroupId == studentGroup.GroupId && x.IsActive &&
                x.Course.IsActive && x.Mentor.IsActive))
            return false;

        _context.StudentGroups.Add(studentGroup);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteStudentGroupAsync(int studentGroupId)
    {
        var entity = await _context.StudentGroups.FirstOrDefaultAsync(x => x.StudentGroupId == studentGroupId);
        if (entity is null)
        {
            return false;
        }

        _context.StudentGroups.Remove(entity);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<StudentGroups?> GetStudentGroupAsync(int studentGroupId)
    {
        return await _context.StudentGroups.AsNoTracking()
            .FirstOrDefaultAsync(x => x.StudentGroupId == studentGroupId && x.IsActive &&
                x.Student.IsActive && x.Group.IsActive);
    }

    public async Task<PagedResult<StudentGroups>> GetStudentGroupsAsync(StudentGroupFilter filter)
    {
        var query = _context.StudentGroups.AsNoTracking()
            .Where(x => x.IsActive == (filter.IsActive ?? true) && x.Student.IsActive && x.Group.IsActive);
        if (filter.StudentId.HasValue) query = query.Where(x => x.StudentId == filter.StudentId.Value);
        if (filter.GroupId.HasValue) query = query.Where(x => x.GroupId == filter.GroupId.Value);
        if (filter.Status.HasValue) query = query.Where(x => x.Status == filter.Status.Value);

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.StudentGroupId)
            .Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<StudentGroups>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> DeactivateStudentGroupAsync(int studentGroupId)
    {
        var entity = await _context.StudentGroups
            .FirstOrDefaultAsync(x => x.StudentGroupId == studentGroupId && x.IsActive);
        if (entity is null) return false;
        entity.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStudentGroupAsync(StudentGroups studentGroup)
    {
        var entity = await _context.StudentGroups
            .FirstOrDefaultAsync(x => x.StudentGroupId == studentGroup.StudentGroupId && x.IsActive);
        if (entity is null)
        {
            return false;
        }
        if (!await _context.Students.AnyAsync(x => x.StudentID == studentGroup.StudentId && x.IsActive) ||
            !await _context.Groups.AnyAsync(x => x.GroupId == studentGroup.GroupId && x.IsActive &&
                x.Course.IsActive && x.Mentor.IsActive))
            return false;

        entity.StudentId = studentGroup.StudentId;
        entity.GroupId = studentGroup.GroupId;
        entity.Status = studentGroup.Status;

        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
