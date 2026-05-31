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
// [Authorize(Roles = "Instructor")]
public class InstructorController(AppDbContext db) : ControllerBase
{
    private Guid UserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("trainings")]
    public async Task<ActionResult<List<Training>>> GetTrainings()
    {
        return await db.Trainings
            .AsNoTracking()
            .ToListAsync();
    }
    
    [HttpPost("session/individual")]
    public async Task<ActionResult<Guid>> CreateIndividualSession(CreateIndividualSessionRequest request)
    {
        if (request.StartDate <= DateTime.UtcNow)
            return BadRequest("Invalid date");

        var client = await db.Users
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Id == request.ClientId);

        if (client is null)
            return NotFound("Client not found");

        if (client.Role != UserRole.Client)
            return BadRequest("User is not a client");

        var training = await db.Trainings
            .FirstOrDefaultAsync(x => x.Id == request.TrainingId);

        if (training is null)
            return NotFound("Training not found");

        var start = request.StartDate;
        var end = start.AddMinutes(training.DurationMins);

        var hasConflict = await db.TrainingSessions
            .Where(x => x.InstructorId == UserId)
            .AnyAsync(x =>
                start < x.StartDate.AddMinutes(x.Training.DurationMins)
                && end > x.StartDate);

        if (hasConflict)
            return BadRequest("Instructor already has training at this time");

        var session = new TrainingSession
        {
            TrainingId = request.TrainingId,
            InstructorId = UserId,
            StartDate = request.StartDate,
            Price = request.Price,
        };

        var booking = new Booking
        {
            TrainingSessionId = session.Id,
            UserId = request.ClientId,
        };

        db.TrainingSessions.Add(session);
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        return Ok(session.Id);
    }

    [HttpPost("training")]
    public async Task<ActionResult<Guid>> CreateTraining(CreateTrainingRequest request)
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

    [HttpPatch("training/{trainingId:guid}")]
    public async Task<IActionResult> UpdateTraining(Guid trainingId, UpdateTrainingRequest request)
    {
        var training = await db.Trainings.FindAsync(trainingId);
        if (training is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(request.Title))
            training.Title = request.Title;

        if (!string.IsNullOrWhiteSpace(request.Description))
            training.Description = request.Description;

        if (request.DurationMins.HasValue)
        {
            if (request.DurationMins.Value <= 0)
                return BadRequest("Duration must be positive.");

            training.DurationMins = request.DurationMins.Value;
        }

        if (request.Type.HasValue)
            training.TrainingType = request.Type.Value;

        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpGet("schedule")]
    public async Task<ActionResult<List<InstructorScheduleDto>>> GetMySchedule()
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
    Guid SessionId,
    DateTime StartDate,
    decimal Price,
    string TrainingTitle,
    int Bookings);

public record CreateTrainingRequest(
    [Required] string Title,
    [Required] string Description,
    [Required] int DurationMins,
    [Required] TrainingType Type);

public record CreateIndividualSessionRequest(
    [Required] Guid TrainingId,
    [Required] Guid ClientId,
    [Required] DateTime StartDate,
    [Required] [Range(0, 100_000)] decimal Price);

public record UpdateTrainingRequest(
    string? Title,
    string? Description,
    int? DurationMins,
    TrainingType? Type);