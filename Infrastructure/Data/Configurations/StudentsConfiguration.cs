using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class StudentsConfiguration : IEntityTypeConfiguration<Students>
{
    public void Configure(EntityTypeBuilder<Students> builder)
    {
        builder.ToTable("students");
        builder.HasKey(x => x.StudentID);
        builder.Property(x => x.StudentID).HasColumnName("studentid");
        builder.Property(x => x.Fullname).HasColumnName("fullname").IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").IsRequired();
        builder.Property(x => x.Phone).HasColumnName("phone").IsRequired();
        builder.Property(x => x.EnrollmentDate).HasColumnName("enrollmentdate");
        builder.Property(x => x.IsActive).HasColumnName("isactive").HasDefaultValue(true);
    }
}
