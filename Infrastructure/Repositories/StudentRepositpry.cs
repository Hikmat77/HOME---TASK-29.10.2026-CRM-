using Domain.Enum;
using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentRepository(AppDbContext appDbContext) : IStudentRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddStudentAsync(Students student)
    {
        _context.Students.Add(student);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteStudentAsync(int studentId)
    {
        var student = await _context.Students.FirstOrDefaultAsync(x => x.StudentID == studentId);
        if (student is null)
        {
            return false;
        }

        _context.Students.Remove(student);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<Students?> GetStudentAsync(int studentId)
    {
        return await _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(x => x.StudentID == studentId && x.IsActive);
    }

    public async Task<PagedResult<Students>> GetStudentsAsync(StudentFilter filter)
    {
        var query = _context.Students.AsNoTracking().Where(x => x.IsActive == (filter.IsActive ?? true));
        if (!string.IsNullOrWhiteSpace(filter.Fullname))
        {
            var value = filter.Fullname.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Fullname, $"%{value}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            var value = filter.Email.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Email, $"%{value}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            var value = filter.Phone.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Phone, $"%{value}%"));
        }

        return await ToPagedResultAsync(query, filter);
    }

    public async Task<bool> DeactivateStudentAsync(int studentId)
    {
        var student = await _context.Students.FirstOrDefaultAsync(x => x.StudentID == studentId && x.IsActive);
        if (student is null) return false;
        student.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStudentAsync(Students student)
    {
        var existingStudent = await _context.Students.FirstOrDefaultAsync(x => x.StudentID == student.StudentID && x.IsActive);
        if (existingStudent is null)
        {
            return false;
        }

        existingStudent.Fullname = student.Fullname;
        existingStudent.Email = student.Email;
        existingStudent.Phone = student.Phone;
        existingStudent.EnrollmentDate = student.EnrollmentDate;

        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<List<dynamic>> GetStudentsWithGroupsAsync()
    {
        var students = await _context.Students
            .Where(s => s.IsActive && s.StudentGroups.Any(sg => sg.IsActive && sg.Group.IsActive))
            .Include(s => s.StudentGroups.Where(sg => sg.IsActive && sg.Group.IsActive))
            .ThenInclude(sg => sg.Group)
            .AsNoTracking()
            .ToListAsync();

        var result = students
            .SelectMany(s => s.StudentGroups.Select(sg => new
            {
                studentid = s.StudentID,
                fullname = s.Fullname,
                groupname = sg.Group.GroupName
            }))
            .OrderBy(x => x.studentid)
            .ToList();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<List<Students>> GetStudentsWithoutGroupsAsync()
    {
        return await _context.Students
            .Where(s => s.IsActive && !s.StudentGroups.Any(sg => sg.IsActive && sg.Group.IsActive))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Students>> GetDroppedOutStudentsAsync()
    {
        return await _context.Students
            .Where(s => s.IsActive && s.StudentGroups.Any(sg => sg.IsActive && sg.Group.IsActive && sg.Status == StudentGroupStatus.Left))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Students>> GetGraduatedStudentsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _context.Students
            .Where(s => s.IsActive && s.StudentGroups.Any(sg => sg.IsActive && sg.Group.IsActive && sg.Group.EndDate < today))
            .AsNoTracking()
            .ToListAsync();
    }

    private static async Task<PagedResult<Students>> ToPagedResultAsync(
        IQueryable<Students> query,
        StudentFilter filter)
    {
        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.StudentID)
            .Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<Students>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }
}