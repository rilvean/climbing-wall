using ClimbingWall.Persistence.Models;
using ClimbingWall.Persistence.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClimbingWall.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Fullname)
            .HasMaxLength(User.MaxNameLength)
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .HasConversion(
                v => v.ToString(),
                s => PhoneNumber.Create(s))
            .HasMaxLength(PhoneNumber.MaxLenght)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasConversion(
                v => v.ToString(),
                s => Email.Create(s))
            .HasMaxLength(Email.MaxLenght)
            .IsRequired();

        builder.Property(x => x.PasswordHash)
            .IsRequired();

        builder.Property(x => x.Gender);

        builder.Property(x => x.BirthDate)
            .HasColumnType("datetime2")
            .HasPrecision(0)
            .IsRequired();

        builder.Property(x => x.IsDeleted);

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.PhoneNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}