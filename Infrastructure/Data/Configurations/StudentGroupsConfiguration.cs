using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class StudentGroupsConfiguration : IEntityTypeConfiguration<StudentGroups>
{
    public void Configure(EntityTypeBuilder<StudentGroups> builder)
    {
        builder.ToTable("studentgroups");
        builder.HasKey(x => x.StudentGroupId);
        builder.Property(x => x.StudentGroupId).HasColumnName("studentgroupid");
        builder.Property(x => x.StudentId).HasColumnName("studentid");
        builder.Property(x => x.GroupId).HasColumnName("groupid");
        builder.Property(x => x.Status).HasColumnName("status");
        builder.Property(x => x.IsActive).HasColumnName("isactive").HasDefaultValue(true);

        builder.HasOne(x => x.Student)
            .WithMany(x => x.StudentGroups)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Group)
            .WithMany(x => x.StudentGroups)
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
