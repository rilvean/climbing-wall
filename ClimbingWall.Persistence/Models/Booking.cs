using ClimbingWall.Persistence.Enums;

namespace ClimbingWall.Persistence.Models;

public class Booking
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    public Guid TrainingSessionId { get; init; }

    public User User { get; set; } = null!;
    public TrainingSession TrainingSession { get; set; } = null!;
}