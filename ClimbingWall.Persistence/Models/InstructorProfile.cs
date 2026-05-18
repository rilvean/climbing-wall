namespace ClimbingWall.Persistence.Models;

public class InstructorProfile
{
    public Guid UserId { get; init; }
    public required string Description { get; set; }

    public DateTime EmploymentDate
    {
        get;
        set
        {
            if (value > DateTime.UtcNow)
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

            if (EmploymentDate.Date > today.AddYears(-years))
                years--;

            return years + PreviousExperienceYears;
        }
    }

    public required User User { get; set; }
}