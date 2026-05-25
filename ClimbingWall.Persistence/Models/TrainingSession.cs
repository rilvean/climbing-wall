namespace ClimbingWall.Persistence.Models;

public class TrainingSession
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid TrainingId { get; set; }
    public Guid? InstructorId { get; set; }

    public DateTime StartDate { get; set; }

    public decimal Price { get; set; }
    public bool CanBooking { get; set; } = true;

    public Training Training { get; set; } = null!;
    public User? Instructor { get; set; }
}