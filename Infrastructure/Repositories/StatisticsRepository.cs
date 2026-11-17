using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StatisticsRepository(AppDbContext appDbContext) : IStatisticsRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<List<DateTime>> GetAllStartDatesAsync()
    {
        return await _context.Groups
            .Select(g => g.StartDate.ToDateTime(TimeOnly.MinValue))
            .Distinct()
            .OrderBy(date => date)
            .ToListAsync();
    }

    public async Task<int> GetTotalCoursesCountAsync()
    {
        return await _context.Courses.CountAsync();
    }

    public async Task<int> GetTotalGroupsCountAsync()
    {
        return await _context.Groups.CountAsync();
    }

    public async Task<int> GetTotalMentorsCountAsync()
    {
        return await _context.Mentors.CountAsync();
    }

    public async Task<int> GetTotalStudentsCountAsync()
    {
        return await _context.Students.CountAsync();
    }
}