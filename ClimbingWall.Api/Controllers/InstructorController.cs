using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Enums;
using ClimbingWall.Persistence.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[ApiController]
[Route("instructor")]
[Authorize(Roles = "Instructor")]
public class InstructorController(AppDbContext db) : ControllerBase
{
    private Guid UserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("session/individual")]
    public async Task<IActionResult> CreateIndividualSession(CreateSessionRequest request)
    {
        if (request.StartDate <= DateTime.UtcNow)
            return BadRequest("Invalid date");

        var session = new TrainingSession
        {
            TrainingId = request.TrainingId,
            InstructorId = UserId,
            StartDate = request.StartDate,
            Price = request.Price,
            CanBooking = true
        };

        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        return Ok(session.Id);
    }

    [HttpPost("training")]
    public async Task<IActionResult> CreateTraining(CreateTrainingRequest request)
    {
        var training = new Training
        {
            Title = request.Title,
            Description = request.Description,
            DurationMins = request.DurationMins,
            TrainingType = request.Type,
        };

        db.Trainings.Add(training);
        await db.SaveChangesAsync();

        return Ok(training.Id);
    }

    [HttpGet("schedule")]
    public async Task<IActionResult> GetMySchedule()
    {
        var data = await db.TrainingSessions
            .Where(x => x.InstructorId == UserId)
            .Select(x => new InstructorScheduleDto(
                x.Id,
                x.StartDate,
                x.Price,
                x.Training.Title,
                db.Bookings.Count(b => b.TrainingSessionId == x.Id
                )))
            .ToListAsync();

        return Ok(data);
    }
}

public record InstructorScheduleDto(
    Guid Id,
    DateTime StartDate,
    decimal Price,
    string TrainingTitle,
    int Bookings);

public record CreateTrainingRequest(
    [Required] string Title,
    [Required] string Description,
    [Required] int DurationMins,
    [Required] TrainingType Type);

public record CreateSessionRequest(
    [Required] Guid TrainingId,
    [Required] DateTime StartDate,
    [Required] [Range(0, 100_000)] decimal Price);