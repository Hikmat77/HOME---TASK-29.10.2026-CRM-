using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class GroupsConfiguration : IEntityTypeConfiguration<Groups>
{
    public void Configure(EntityTypeBuilder<Groups> builder)
    {
        builder.ToTable("groups");
        builder.HasKey(x => x.GroupId);
        builder.Property(x => x.GroupId).HasColumnName("groupid");
        builder.Property(x => x.GroupName).HasColumnName("groupname").IsRequired();
        builder.Property(x => x.CourseId).HasColumnName("courseid");
        builder.Property(x => x.MentorId).HasColumnName("mentorid");
        builder.Property(x => x.StartDate).HasColumnName("startdate");
        builder.Property(x => x.EndDate).HasColumnName("enddate");
        builder.Property(x => x.IsActive).HasColumnName("isactive").HasDefaultValue(true);

        builder.HasOne(x => x.Course)
            .WithMany(x => x.Groups)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Mentor)
            .WithMany(x => x.Groups)
            .HasForeignKey(x => x.MentorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
