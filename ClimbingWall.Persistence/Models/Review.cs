namespace ClimbingWall.Persistence.Models;

public class Review
{
    public const int CommentMaxLength = 255;

    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid InstructorId { get; init; }
    public Guid AuthorId { get; init; }

    public int Rating
    {
        get;
        set
        {
            field = value switch
            {
                >= 0 and <= 5 => value,
                _ => throw new ArgumentOutOfRangeException(nameof(Rating), Rating, "Rating must be between 0 and 5")
            };
        }
    }

    public string? Comment
    {
        get;
        set
        {
            if (value is not null && value.Length > CommentMaxLength)
                throw new ArgumentOutOfRangeException(
                    nameof(Comment),
                    CommentMaxLength,
                    $"Comment cannot be longer than {CommentMaxLength} characters");
            field = value;
        }
    }

    public DateTime Date { get; init; } = DateTime.UtcNow;

    public User Instructor { get; set; } = null!;
    public User Author { get; set; } = null!;
}