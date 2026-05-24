namespace ClimbingWall.Persistence.Models;

public class InstructorProfile
{
    public Guid UserId { get; init; }
    public required string Description { get; set; }

    public DateOnly EmploymentDate
    {
        get;
        set
        {
            if (value > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new ArgumentOutOfRangeException(
                    nameof(EmploymentDate),
                    EmploymentDate,
                    "Employment date cannot be in the future.");
            field = value;
        }
    }

    public int PreviousExperienceYears { get; set; }

    public int ExperienceYears
    {
        get
        {
            var today = DateTime.UtcNow;
            var years = today.Year - EmploymentDate.Year;

            if (EmploymentDate > DateOnly.FromDateTime(today.AddYears(-years)))
                years--;

            return years + PreviousExperienceYears;
        }
    }

    public required User User { get; set; }
}