using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class ScheduleController : ControllerBase
{
    [HttpGet("[action]")]
    public async Task<ActionResult<List<TrainingScheduleDto>>> Get(AppDbContext db)
    {
        return await db.TrainingSessions
            .AsNoTracking()
            .Select(ts => new TrainingScheduleDto(
                ts.Training.Title,
                ts.Training.Description,
                ts.Training.TrainingType,
                ts.Training.DurationMins,
                ts.StartDate,
                ts.Price,
                new InstructorScheduleDto(
                    db.Users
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

public record TrainingScheduleDto(
    string Title,
    string Description,
    TrainingType Type,
    int DurationMins,
    DateTime StartDate,
    decimal Price,
    InstructorScheduleDto? Instructor,
    int BookingsCount
);

public record InstructorScheduleDto(
    string Name,
    int ExperienceYears,
    double Rating);