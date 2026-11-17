using Domain.Enum;
using Domain.Interfaces;
using Domain.Models;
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

    public async Task<Students> GetStudentAsync(int studentId)
    {
        var result = await _context.Students.FirstOrDefaultAsync(x => x.StudentID == studentId);
        return result ?? new Students();
    }

    public async Task<List<Students>> GetStudentsAsync()
    {
        return await _context.Students.AsNoTracking().ToListAsync();
    }

    public async Task<bool> UpdateStudentAsync(Students student)
    {
        var existingStudent = await _context.Students.FirstOrDefaultAsync(x => x.StudentID == student.StudentID);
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
        var result = await (
            from s in _context.Students
            join sg in _context.StudentGroups on s.StudentID equals sg.StudentId
            join g in _context.Groups on sg.GroupId equals g.GroupId
            orderby s.StudentID
            select new { s.StudentID, s.Fullname, g.GroupName }
        ).ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<List<Students>> GetStudentsWithoutGroupsAsync()
    {
        return await _context.Students
            .Where(s => !_context.StudentGroups.Any(sg => sg.StudentId == s.StudentID))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Students>> GetDroppedOutStudentsAsync()
    {
        return await _context.Students
            .Where(s => _context.StudentGroups.Any(sg => sg.StudentId == s.StudentID && sg.Status == StudentGroupStatus.Left))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Students>> GetGraduatedStudentsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _context.Students
            .Where(s => _context.StudentGroups.Any(sg =>
                sg.StudentId == s.StudentID &&
                _context.Groups.Any(g => g.GroupId == sg.GroupId && g.EndDate < today)))
            .AsNoTracking()
            .ToListAsync();
    }
}