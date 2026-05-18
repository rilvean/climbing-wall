using ClimbingWall.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClimbingWall.Persistence.Configurations;

public class InstructorProfileConfiguration : IEntityTypeConfiguration<InstructorProfile>
{
    public void Configure(EntityTypeBuilder<InstructorProfile> builder)
    {
        builder.HasKey(x => x.UserId);

        builder.Property(x => x.Description)
            .IsRequired();

        builder.Property(x => x.EmploymentDate)
            .HasColumnType("datetime2")
            .HasPrecision(0)
            .IsRequired();

        builder.Property(x => x.PreviousExperienceYears)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Ignore(x => x.ExperienceYears);

        builder.HasOne(x => x.User)
            .WithOne()
            .HasForeignKey<InstructorProfile>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}