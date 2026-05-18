namespace ClimbingWall.Persistence.Models;

public class TrainingSession
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid TrainingId { get; set; }
    public Guid? InstructorId { get; set; }

    public DateTime StartDate
    {
        get;
        set
        {
            if (value <= DateTime.UtcNow)
                throw new ArgumentOutOfRangeException(
                    nameof(StartDate),
                    StartDate,
                    "Start date cannot be in the past.");
            field = value;
        }
    }

    public decimal Price { get; set; }
    public bool CanBooking { get; set; }

    public Training Training { get; set; } = null!;
}