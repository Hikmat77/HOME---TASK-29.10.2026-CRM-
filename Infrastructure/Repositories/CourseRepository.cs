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
        var result = await (
            from c in _context.Courses
            join g in _context.Groups on c.CourseId equals g.CourseId into courseGroups
            from g in courseGroups.DefaultIfEmpty()
            join sg in _context.StudentGroups on g.GroupId equals sg.GroupId into studentGroups
            from sg in studentGroups.DefaultIfEmpty()
            group new { c, sg } by new { c.CourseId, c.Title } into grouped
            orderby grouped.Key.CourseId
            select new
            {
                grouped.Key.CourseId,
                grouped.Key.Title,
                StudentCount = grouped.Select(x => x.sg.StudentId).Distinct().Count()
            }
        ).ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<dynamic> GetMostPopularCourseAsync()
    {
        var result = await (
            from c in _context.Courses
            join g in _context.Groups on c.CourseId equals g.CourseId into courseGroups
            from g in courseGroups.DefaultIfEmpty()
            join sg in _context.StudentGroups on g.GroupId equals sg.GroupId into studentGroups
            from sg in studentGroups.DefaultIfEmpty()
            group new { c, sg } by new { c.CourseId, c.Title } into grouped
            orderby grouped.Select(x => x.sg.StudentId).Distinct().Count() descending, grouped.Key.CourseId
            select new
            {
                grouped.Key.CourseId,
                grouped.Key.Title,
                StudentCount = grouped.Select(x => x.sg.StudentId).Distinct().Count()
            }
        ).FirstOrDefaultAsync();

        return result ?? new { CourseId = 0, Title = string.Empty, StudentCount = 0 };
    }

    public async Task<List<dynamic>> GetLeastPopularCoursesAsync()
    {
        var result = await (
            from c in _context.Courses
            join g in _context.Groups on c.CourseId equals g.CourseId into courseGroups
            from g in courseGroups.DefaultIfEmpty()
            join sg in _context.StudentGroups on g.GroupId equals sg.GroupId into studentGroups
            from sg in studentGroups.DefaultIfEmpty()
            group new { c, sg } by new { c.CourseId, c.Title } into grouped
            orderby grouped.Select(x => x.sg.StudentId).Distinct().Count() ascending, grouped.Key.CourseId
            select new
            {
                grouped.Key.CourseId,
                grouped.Key.Title,
                StudentCount = grouped.Select(x => x.sg.StudentId).Distinct().Count()
            }
        ).Take(3).ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<List<dynamic>> GetTopThreeCoursesAsync()
    {
        var result = await (
            from c in _context.Courses
            join g in _context.Groups on c.CourseId equals g.CourseId into courseGroups
            from g in courseGroups.DefaultIfEmpty()
            join sg in _context.StudentGroups on g.GroupId equals sg.GroupId into studentGroups
            from sg in studentGroups.DefaultIfEmpty()
            group new { c, sg } by new { c.CourseId, c.Title } into grouped
            orderby grouped.Select(x => x.sg.StudentId).Distinct().Count() descending, grouped.Key.CourseId
            select new
            {
                grouped.Key.CourseId,
                grouped.Key.Title,
                StudentCount = grouped.Select(x => x.sg.StudentId).Distinct().Count()
            }
        ).Take(3).ToListAsync();

        return result.Cast<dynamic>().ToList();
    }

    public async Task<int> GetTotalCoursesCountAsync()
    {
        return await _context.Courses.CountAsync();
    }
}