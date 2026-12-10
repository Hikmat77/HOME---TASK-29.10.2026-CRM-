using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    public DbSet<Students> Students => Set<Students>();
    public DbSet<Courses> Courses => Set<Courses>();
    public DbSet<Groups> Groups => Set<Groups>();
    public DbSet<Mentors> Mentors => Set<Mentors>();
    public DbSet<StudentGroups> StudentGroups => Set<StudentGroups>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}