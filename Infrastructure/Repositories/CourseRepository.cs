using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CourseRepository(AppDbContext appDbContext) : ICourseRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddCourseAsync(Courses course)
    {
        _context.Courses.Add(course);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteCourseAsync(int courseId)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(x => x.CourseId == courseId);
        if (course is null)
        {
            return false;
        }

        _context.Courses.Remove(course);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<Courses?> GetCourseAsync(int courseId)
    {
        return await _context.Courses.AsNoTracking()
            .FirstOrDefaultAsync(x => x.CourseId == courseId && x.IsActive);
    }

    public async Task<PagedResult<Courses>> GetCoursesAsync(CourseFilter filter)
    {
        var query = _context.Courses.AsNoTracking().Where(x => x.IsActive == (filter.IsActive ?? true));
        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            var value = filter.Title.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Title, $"%{value}%"));
        }
        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.CourseId)
            .Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<Courses>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> DeactivateCourseAsync(int courseId)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(x => x.CourseId == courseId && x.IsActive);
        if (course is null) return false;
        course.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateCourseAsync(Courses course)
    {
        var existingCourse = await _context.Courses.FirstOrDefaultAsync(x => x.CourseId == course.CourseId && x.IsActive);
        if (existingCourse is null)
        {
            return false;
        }

        existingCourse.Title = course.Title;
        existingCourse.Description = course.Description;
        existingCourse.DurationWeeks = course.DurationWeeks;

        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<List<dynamic>> GetStudentsPerCourseAsync()
    {
        var result = await _context.Courses.Where(c => c.IsActive)
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups.Where(sg => g.IsActive && sg.IsActive && sg.Student.IsActive))
                    .Select(sg => sg.StudentId)
                    .Distinct()
                    .Count()
            })
            .OrderBy(x => x.courseid)
            .ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<dynamic> GetMostPopularCourseAsync()
    {
        var result = await _context.Courses.Where(c => c.IsActive)
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups.Where(sg => g.IsActive && sg.IsActive && sg.Student.IsActive))
                    .Select(sg => sg.StudentId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(x => x.studentcount)
            .ThenBy(x => x.courseid)
            .FirstOrDefaultAsync();

        return result ?? new { courseid = 0, title = string.Empty, studentcount = 0 };
    }

    public async Task<List<dynamic>> GetLeastPopularCoursesAsync()
    {
        var result = await _context.Courses.Where(c => c.IsActive)
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups.Where(sg => g.IsActive && sg.IsActive && sg.Student.IsActive))
                    .Select(sg => sg.StudentId)
                    .Distinct()
                    .Count()
            })
            .OrderBy(x => x.studentcount)
            .ThenBy(x => x.courseid)
            .Take(3)
            .ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<List<dynamic>> GetTopThreeCoursesAsync()
    {
        var result = await _context.Courses.Where(c => c.IsActive)
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups.Where(sg => g.IsActive && sg.IsActive && sg.Student.IsActive))
                    .Select(sg => sg.StudentId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(x => x.studentcount)
            .ThenBy(x => x.courseid)
            .Take(3)
            .ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<int> GetTotalCoursesCountAsync()
    {
        return await _context.Courses.CountAsync(x => x.IsActive);
    }
}