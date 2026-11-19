using Domain.Interfaces;
using Domain.Models;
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

    public async Task<Courses> GetCourseAsync(int courseId)
    {
        var result = await _context.Courses.FirstOrDefaultAsync(x => x.CourseId == courseId);
        return result ?? new Courses();
    }

    public async Task<List<Courses>> GetCoursesAsync()
    {
        return await _context.Courses.AsNoTracking().ToListAsync();
    }

    public async Task<bool> UpdateCourseAsync(Courses course)
    {
        var existingCourse = await _context.Courses.FirstOrDefaultAsync(x => x.CourseId == course.CourseId);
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
        var result = await _context.Courses
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups)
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
        var result = await _context.Courses
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups)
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
        var result = await _context.Courses
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups)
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
        var result = await _context.Courses
            .Select(c => new
            {
                courseid = c.CourseId,
                title = c.Title,
                studentcount = c.Groups
                    .SelectMany(g => g.StudentGroups)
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
        return await _context.Courses.CountAsync();
    }
}