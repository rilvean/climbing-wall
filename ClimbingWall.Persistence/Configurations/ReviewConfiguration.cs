using ClimbingWall.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClimbingWall.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.AuthorId)
            .IsRequired();

        builder.Property(x => x.Comment)
            .HasMaxLength(Review.CommentMaxLength)
            .IsRequired(false);

        builder.Property(x => x.Date)
            .ValueGeneratedNever()
            .IsRequired();

        builder.HasOne(x => x.Instructor)
            .WithMany()
            .HasForeignKey(x => x.InstructorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Author)
            .WithMany()
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.InstructorId, x.AuthorId })
            .IsUnique();
    }
}