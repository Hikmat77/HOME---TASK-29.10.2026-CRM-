using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class MentorsConfiguration : IEntityTypeConfiguration<Mentors>
{
    public void Configure(EntityTypeBuilder<Mentors> builder)
    {
        builder.ToTable("mentors");
        builder.HasKey(x => x.MentorId);
        builder.Property(x => x.MentorId).HasColumnName("mentorid");
        builder.Property(x => x.FullName).HasColumnName("fullname").IsRequired();
        builder.Property(x => x.Email).HasColumnName("email").IsRequired();
        builder.Property(x => x.Phone).HasColumnName("phone").IsRequired();
        builder.Property(x => x.Specialization).HasColumnName("specialization").IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("isactive").HasDefaultValue(true);
    }
}
