using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentGroupRepository(AppDbContext appDbContext) : IStudentGroupRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddStudentGroupAsync(StudentGroups studentGroup)
    {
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

    public async Task<StudentGroups> GetStudentGroupAsync(int studentGroupId)
    {
        var result = await _context.StudentGroups.FirstOrDefaultAsync(x => x.StudentGroupId == studentGroupId);
        return result ?? new StudentGroups();
    }

    public async Task<List<StudentGroups>> GetStudentGroupsAsync()
    {
        return await _context.StudentGroups.AsNoTracking().ToListAsync();
    }

    public async Task<bool> UpdateStudentGroupAsync(StudentGroups studentGroup)
    {
        var entity = await _context.StudentGroups.FirstOrDefaultAsync(x => x.StudentGroupId == studentGroup.StudentGroupId);
        if (entity is null)
        {
            return false;
        }

        entity.StudentId = studentGroup.StudentId;
        entity.GroupId = studentGroup.GroupId;
        entity.Status = studentGroup.Status;

        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
