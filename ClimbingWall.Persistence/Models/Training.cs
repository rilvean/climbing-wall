using ClimbingWall.Persistence.Enums;

namespace ClimbingWall.Persistence.Models;

public class Training
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; set; }
    public required string Description { get; set; }
    public int DurationMins { get; set; } = 90;
    public TrainingType TrainingType { get; set; } = TrainingType.Group;
}