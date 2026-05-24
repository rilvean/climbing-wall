using ClimbingWall.Persistence.Enums;
using ClimbingWall.Persistence.ValueObjects;

namespace ClimbingWall.Persistence.Models;

public class User
{
    public const int MaxNameLength = 50;

    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Fullname
    {
        get;
        set
        {
            if (value.Length >= MaxNameLength)
                throw new ArgumentOutOfRangeException(
                    nameof(Fullname),
                    Fullname,
                    $"Fullname cannot be longer than  {MaxNameLength} characters.");
            field = value;
        }
    }

    public required PhoneNumber PhoneNumber { get; set; }
    public required Email Email { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; } = UserRole.Client;
    public Gender Gender { get; set; } = Gender.Unknown;

    public DateOnly BirthDate
    {
        get;
        set
        {
            if (value >= DateOnly.FromDateTime(DateTime.UtcNow))
                throw new ArgumentOutOfRangeException(
                    nameof(BirthDate),
                    BirthDate,
                    "Birth date cannot be in the future.");
            field = value;
        }
    }

    public bool IsDeleted { get; set; }
}