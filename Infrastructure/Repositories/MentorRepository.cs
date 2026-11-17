using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MentorRepository(AppDbContext appDbContext) : IMentorRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddMentorAsync(Mentors mentor)
    {
        _context.Mentors.Add(mentor);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteMentorAsync(int mentorId)
    {
        var mentor = await _context.Mentors.FirstOrDefaultAsync(x => x.MentorId == mentorId);
        if (mentor is null)
        {
            return false;
        }

        _context.Mentors.Remove(mentor);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<Mentors> GetMentorAsync(int mentorId)
    {
        var result = await _context.Mentors.FirstOrDefaultAsync(x => x.MentorId == mentorId);
        return result ?? new Mentors();
    }

    public async Task<List<Mentors>> GetMentorsAsync()
    {
        return await _context.Mentors.AsNoTracking().ToListAsync();
    }

    public async Task<List<dynamic>> GetMentorsWithMultipleCoursesAsync()
    {
        var result = await (
            from m in _context.Mentors
            join g in _context.Groups on m.MentorId equals g.MentorId
            group g by new { m.MentorId, m.FullName } into grouped
            where grouped.Select(x => x.CourseId).Distinct().Count() > 1
            select new
            {
                grouped.Key.MentorId,
                grouped.Key.FullName,
                CourseCount = grouped.Select(x => x.CourseId).Distinct().Count()
            }
        ).ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<dynamic> GetMentorWithMostStudentsAsync()
    {
        var result = await (
            from m in _context.Mentors
            join g in _context.Groups on m.MentorId equals g.MentorId into mentorGroups
            from g in mentorGroups.DefaultIfEmpty()
            join sg in _context.StudentGroups on g.GroupId equals sg.GroupId into groupStudents
            from sg in groupStudents.DefaultIfEmpty()
            group new { m, sg } by new { m.MentorId, m.FullName } into grouped
            orderby grouped.Select(x => x.sg.StudentId).Distinct().Count() descending
            select new
            {
                grouped.Key.MentorId,
                grouped.Key.FullName,
                StudentCount = grouped.Select(x => x.sg.StudentId).Distinct().Count()
            }
        ).FirstOrDefaultAsync();

        return result ?? new { MentorId = 0, FullName = string.Empty, StudentCount = 0 };
    }

    public async Task<int> GetTotalMentorsCountAsync()
    {
        return await _context.Mentors.CountAsync();
    }

    public async Task<bool> UpdateMentorAsync(Mentors mentor)
    {
        var existingMentor = await _context.Mentors.FirstOrDefaultAsync(x => x.MentorId == mentor.MentorId);
        if (existingMentor is null)
        {
            return false;
        }

        existingMentor.FullName = mentor.FullName;
        existingMentor.Email = mentor.Email;
        existingMentor.Phone = mentor.Phone;
        existingMentor.Specialization = mentor.Specialization;

        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
