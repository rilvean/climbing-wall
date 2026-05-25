using ClimbingWall.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClimbingWall.Persistence.Configurations;

public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.TrainingId)
            .IsRequired();

        builder.Property(x => x.InstructorId)
            .IsRequired(false);

        builder.Property(x => x.StartDate)
            .HasColumnType("datetime2")
            .HasPrecision(0)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.CanBooking);

        builder.HasOne(x => x.Training)
            .WithMany()
            .HasForeignKey(x => x.TrainingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Instructor)
            .WithMany()
            .HasForeignKey(x => x.InstructorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}