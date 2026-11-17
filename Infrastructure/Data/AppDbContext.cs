using System.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    private const string ConnectionString = "Host=localhost;Port=5432;Database=CRM;Username=postgres;Password=1234";

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Students> Students { get; set; }
    public DbSet<Courses> Courses { get; set; }
    public DbSet<Groups> Groups { get; set; }
    public DbSet<Mentors> Mentors { get; set; }
    public DbSet<StudentGroups> StudentGroups { get; set; }

    public IDbConnection Connection() => new NpgsqlConnection(ConnectionString);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Students>(entity =>
        {
            entity.ToTable("students");
            entity.HasKey(x => x.StudentID);
            entity.Property(x => x.StudentID).HasColumnName("studentid");
            entity.Property(x => x.Fullname).HasColumnName("fullname");
            entity.Property(x => x.Email).HasColumnName("email");
            entity.Property(x => x.Phone).HasColumnName("phone");
            entity.Property(x => x.EnrollmentDate).HasColumnName("enrollmentdate");
        });

        modelBuilder.Entity<Courses>(entity =>
        {
            entity.ToTable("courses");
            entity.HasKey(x => x.CourseId);
            entity.Property(x => x.CourseId).HasColumnName("courseid");
            entity.Property(x => x.Title).HasColumnName("title");
            entity.Property(x => x.Description).HasColumnName("description");
            entity.Property(x => x.DurationWeeks).HasColumnName("durationweeks");
        });

        modelBuilder.Entity<Groups>(entity =>
        {
            entity.ToTable("groups");
            entity.HasKey(x => x.GroupId);
            entity.Property(x => x.GroupId).HasColumnName("groupid");
            entity.Property(x => x.GroupName).HasColumnName("groupname");
            entity.Property(x => x.CourseId).HasColumnName("courseid");
            entity.Property(x => x.MentorId).HasColumnName("mentorid");
            entity.Property(x => x.StartDate).HasColumnName("startdate");
            entity.Property(x => x.EndDate).HasColumnName("enddate");
        });

        modelBuilder.Entity<Mentors>(entity =>
        {
            entity.ToTable("mentors");
            entity.HasKey(x => x.MentorId);
            entity.Property(x => x.MentorId).HasColumnName("mentorid");
            entity.Property(x => x.FullName).HasColumnName("fullname");
            entity.Property(x => x.Email).HasColumnName("email");
            entity.Property(x => x.Phone).HasColumnName("phone");
            entity.Property(x => x.Specialization).HasColumnName("specialization");
        });

        modelBuilder.Entity<StudentGroups>(entity =>
        {
            entity.ToTable("studentgroups");
            entity.HasKey(x => x.StudentGroupId);
            entity.Property(x => x.StudentGroupId).HasColumnName("studentgroupid");
            entity.Property(x => x.StudentId).HasColumnName("studentid");
            entity.Property(x => x.GroupId).HasColumnName("groupid");
            entity.Property(x => x.Status).HasColumnName("status");
        });

        base.OnModelCreating(modelBuilder);
    }
}