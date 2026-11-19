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
        var result = await _context.Mentors
            .Where(m => m.Groups.Select(g => g.CourseId).Distinct().Count() > 1)
            .Select(m => new
            {
                mentorid = m.MentorId,
                fullname = m.FullName,
                coursecount = m.Groups.Select(g => g.CourseId).Distinct().Count()
            })
            .ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<dynamic> GetMentorWithMostStudentsAsync()
    {
        var result = await _context.Mentors
            .Select(m => new
            {
                mentorid = m.MentorId,
                fullname = m.FullName,
                studentcount = m.Groups
                    .SelectMany(g => g.StudentGroups)
                    .Select(sg => sg.StudentId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(x => x.studentcount)
            .FirstOrDefaultAsync();

        return result ?? new { mentorid = 0, fullname = string.Empty, studentcount = 0 };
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
