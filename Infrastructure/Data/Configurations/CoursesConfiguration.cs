using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class CoursesConfiguration : IEntityTypeConfiguration<Courses>
{
    public void Configure(EntityTypeBuilder<Courses> builder)
    {
        builder.ToTable("courses");
        builder.HasKey(x => x.CourseId);
        builder.Property(x => x.CourseId).HasColumnName("courseid");
        builder.Property(x => x.Title).HasColumnName("title").IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").IsRequired();
        builder.Property(x => x.DurationWeeks).HasColumnName("durationweeks");
        builder.Property(x => x.IsActive).HasColumnName("isactive").HasDefaultValue(true);
    }
}
