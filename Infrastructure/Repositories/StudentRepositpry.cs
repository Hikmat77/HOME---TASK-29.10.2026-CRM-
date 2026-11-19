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
        var students = await _context.Students
            .Where(s => s.StudentGroups.Any())
            .Include(s => s.StudentGroups)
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
            .Where(s => !s.StudentGroups.Any())
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Students>> GetDroppedOutStudentsAsync()
    {
        return await _context.Students
            .Where(s => s.StudentGroups.Any(sg => sg.Status == StudentGroupStatus.Left))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Students>> GetGraduatedStudentsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _context.Students
            .Where(s => s.StudentGroups.Any(sg => sg.Group.EndDate < today))
            .AsNoTracking()
            .ToListAsync();
    }
}