using ClimbingWall.Persistence.Enums;

namespace ClimbingWall.Persistence.Models;

public class Booking
{
    public Guid UserId { get; init; }
    public Guid TrainingSessionId { get; init; }
    public BookingStatus Status { get; set; } = BookingStatus.Upcoming;
}