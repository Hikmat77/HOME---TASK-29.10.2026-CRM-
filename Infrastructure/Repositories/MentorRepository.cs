using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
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

    public async Task<Mentors?> GetMentorAsync(int mentorId)
    {
        return await _context.Mentors.AsNoTracking()
            .FirstOrDefaultAsync(x => x.MentorId == mentorId && x.IsActive);
    }

    public async Task<PagedResult<Mentors>> GetMentorsAsync(MentorFilter filter)
    {
        var query = _context.Mentors.AsNoTracking()
            .Where(x => x.IsActive == (filter.IsActive ?? true));
        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            var value = filter.FullName.Trim();
            query = query.Where(x => EF.Functions.ILike(x.FullName, $"%{value}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            var value = filter.Email.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Email, $"%{value}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.Specialization))
        {
            var value = filter.Specialization.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Specialization, $"%{value}%"));
        }
        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.MentorId)
            .Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<Mentors>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> DeactivateMentorAsync(int mentorId)
    {
        var mentor = await _context.Mentors.FirstOrDefaultAsync(x => x.MentorId == mentorId && x.IsActive);
        if (mentor is null) return false;
        mentor.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<dynamic>> GetMentorsWithMultipleCoursesAsync()
    {
        var result = await _context.Mentors
            .Where(m => m.IsActive && m.Groups.Any(g => g.IsActive) &&
                m.Groups.Where(g => g.IsActive && g.Course.IsActive).Select(g => g.CourseId).Distinct().Count() > 1)
            .Select(m => new
            {
                mentorid = m.MentorId,
                fullname = m.FullName,
                coursecount = m.Groups.Where(g => g.IsActive && g.Course.IsActive).Select(g => g.CourseId).Distinct().Count()
            })
            .ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<dynamic?> GetMentorWithMostStudentsAsync()
    {
        var result = await _context.Mentors.Where(m => m.IsActive)
            .Select(m => new
            {
                mentorid = m.MentorId,
                fullname = m.FullName,
                studentcount = m.Groups
                    .SelectMany(g => g.StudentGroups.Where(sg =>
                        g.IsActive && g.Course.IsActive && sg.IsActive && sg.Student.IsActive))
                    .Select(sg => sg.StudentId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(x => x.studentcount)
            .FirstOrDefaultAsync();

        return result;
    }

    public async Task<int> GetTotalMentorsCountAsync()
    {
        return await _context.Mentors.CountAsync(x => x.IsActive);
    }

    public async Task<bool> UpdateMentorAsync(Mentors mentor)
    {
        var existingMentor = await _context.Mentors.FirstOrDefaultAsync(x => x.MentorId == mentor.MentorId && x.IsActive);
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
