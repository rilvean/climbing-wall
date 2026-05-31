using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[ApiController]
public class PublicController(AppDbContext db) : ControllerBase
{
    [HttpGet("instructors")]
    public async Task<ActionResult<List<InstructorsDto>>> GetInstructors()
    {
        var result = await db.InstructorProfiles
            .Select(x => new InstructorsDto(
                x.UserId,
                x.User.Fullname,
                x.ExperienceYears,
                db.Reviews
                    .Where(r => r.InstructorId == x.UserId)
                    .Select(r => (double?)r.Rating)
                    .Average() ?? 0
            ))
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("instructors/{instructorId:guid}")]
    public async Task<ActionResult<InstructorDto>> GetInstructor(Guid instructorId)
    {
        var result = await db.InstructorProfiles
            .Where(x => x.UserId == instructorId)
            .Select(x => new InstructorDto(
                x.UserId,
                x.User.Fullname,
                x.Description,
                x.ExperienceYears,
                db.Reviews
                    .Where(r => r.InstructorId == x.UserId)
                    .Select(r => (double?)r.Rating)
                    .Average() ?? 0
            ))
            .FirstOrDefaultAsync();

        return Ok(result);
    }

    [HttpGet("instructors/{instructorId:guid}/reviews")]
    public async Task<ActionResult<List<ReviewDto>>> GetReviews(Guid instructorId)
    {
        var result = await db.Reviews
            .Where(x => x.InstructorId == instructorId)
            .Select(x => new ReviewDto(
                x.AuthorId,
                x.Author.Fullname,
                x.Rating,
                x.Comment,
                x.Date
            ))
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("schedule")]
    public async Task<ActionResult<List<TrainingScheduleDto>>> GetSchedule(
        [FromQuery] string? search,
        [FromQuery] TrainingType? type,
        [FromQuery] Guid? instructorId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var query = db.TrainingSessions
            .AsNoTracking()
            .Where(x => x.Training.TrainingType != TrainingType.Individual);

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(x =>
                x.Training.Title.ToLower().Contains(search) ||
                x.Training.Description.ToLower().Contains(search));
        }

        if (type.HasValue)
            query = query.Where(x => x.Training.TrainingType == type.Value);

        if (instructorId.HasValue)
            query = query.Where(x => x.InstructorId == instructorId.Value);

        if (startDate.HasValue)
            query = query.Where(x => x.StartDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.StartDate <= endDate.Value);

        if (minPrice.HasValue)
            query = query.Where(x => x.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(x => x.Price <= maxPrice.Value);

        return await query
            .Select(ts => new TrainingScheduleDto(
                ts.Id,
                ts.Training.Title,
                ts.Training.Description,
                ts.Training.TrainingType,
                ts.Training.DurationMins,
                ts.StartDate,
                ts.Price,
                new ScheduleInstructorDto(
                    db.Users
                        .Where(x => x.IsDeleted == false)
                        .Where(u => u.Id == ts.InstructorId)
                        .Select(u => u.Fullname)
                        .FirstOrDefault()
                    ?? string.Empty,
                    db.InstructorProfiles
                        .Where(ip => ip.UserId == ts.InstructorId)
                        .Select(ip => (int?)ip.ExperienceYears)
                        .FirstOrDefault()
                    ?? 0,
                    db.Reviews
                        .Where(r => r.InstructorId == ts.InstructorId)
                        .Select(r => (double?)r.Rating)
                        .Average()
                    ?? 0
                ),
                db.Bookings.Count(b => b.TrainingSessionId == ts.Id)
            ))
            .ToListAsync();
    }
}

public record InstructorDto(
    Guid UserId,
    string Fullname,
    string Description,
    int ExperienceYears,
    double Rating);

public record InstructorsDto(
    Guid InstructorId,
    string Fullname,
    int ExperienceYears,
    double Rating);

public record ReviewDto(
    Guid AuthorId,
    string Author,
    int Rating,
    string? Comment,
    DateTime Date);

public record TrainingScheduleDto(
    Guid SessionId,
    string Title,
    string Description,
    TrainingType Type,
    int DurationMins,
    DateTime StartDate,
    decimal Price,
    ScheduleInstructorDto Instructor,
    int BookingsCount
);

public record ScheduleInstructorDto(
    string Fullname,
    int ExperienceYears,
    double Rating);