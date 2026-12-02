using Domain.Enum;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AnalyticsRepository(AppDbContext appDbContext) : IAnalyticsRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<decimal> GetCompletionRateAsync()
    {
        var totalStudents = await _context.StudentGroups
            .Where(x => x.IsActive && x.Student.IsActive && x.Group.IsActive)
            .Select(x => x.StudentId)
            .Distinct()
            .CountAsync();

        if (totalStudents == 0)
        {
            return 0m;
        }

        var completedStudents = await _context.StudentGroups
            .Where(x => x.IsActive && x.Student.IsActive && x.Group.IsActive && x.Status == StudentGroupStatus.Finished)
            .Select(x => x.StudentId)
            .Distinct()
            .CountAsync();

        return Math.Round((completedStudents / (decimal)totalStudents) * 100m, 2);
    }
}
