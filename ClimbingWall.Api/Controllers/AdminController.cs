using System.ComponentModel.DataAnnotations;
using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Enums;
using ClimbingWall.Persistence.Models;
using ClimbingWall.Persistence.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[ApiController]
[Route("admin")]
// [Authorize(Roles = "Administrator")]
public class AdminController(AppDbContext db) : ControllerBase
{
    [HttpGet("session/{sessionId:guid}/bookings")]
    public async Task<ActionResult<List<BookingUsersDto>>> GetBookings(Guid sessionId)
    {
        var result = await db.Bookings
            .Where(x => x.TrainingSessionId == sessionId)
            .Select(x => new BookingUsersDto(
                x.UserId,
                x.User.Fullname,
                db.Users
                    .Where(u =>
                        u.IsDeleted == false
                        && u.Id == x.UserId)
                    .Select(u => u.PhoneNumber)
                    .FirstOrDefault()
            ))
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<UserDto>>> GetUsers([FromQuery] UserRole? role)
    {
        var query = db.Users
            .Where(x => x.IsDeleted == false);

        if (role.HasValue)
            query = query.Where(x => x.Role == role.Value);

        var result = await query
            .Select(x => new UserDto(
                x.Id,
                x.Fullname,
                x.Email.Value,
                x.PhoneNumber.Value,
                x.Role,
                x.Gender,
                x.BirthDate
            ))
            .ToListAsync();

        return Ok(result);
    }

    [HttpPatch("session/{sessionId:guid}/block-bookings")]
    public async Task<IActionResult> BlockBooking(Guid sessionId)
    {
        var session = await db.TrainingSessions.FindAsync(sessionId);
        if (session is null) return NotFound();

        session.CanBooking = false;
        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpPatch("session/{sessionId:guid}")]
    public async Task<IActionResult> UpdateSession(Guid sessionId, UpdateSessionRequest request)
    {
        var sessionInfo = await db.TrainingSessions
            .Where(x => x.Id == sessionId)
            .Select(x => new
            {
                Session = x,
                x.Training.DurationMins,
                x.StartDate
            })
            .FirstOrDefaultAsync();

        if (sessionInfo is null) return NotFound();

        // Check if session is completed
        var endTime = sessionInfo.StartDate.AddMinutes(sessionInfo.DurationMins);
        if (DateTime.UtcNow > endTime)
            return BadRequest("Cannot edit completed session.");

        var session = sessionInfo.Session;

        if (request.StartDate.HasValue)
        {
            if (request.StartDate.Value <= DateTime.UtcNow)
                return BadRequest("Start date cannot be in the past.");

            var training = await db.Trainings.FindAsync(session.TrainingId);
            if (training is null) return NotFound("Training not found.");

            var start = request.StartDate.Value;
            var end = start.AddMinutes(training.DurationMins);

            var hasConflict = await db.TrainingSessions
                .Where(x => x.InstructorId == session.InstructorId && x.Id != sessionId)
                .AnyAsync(x =>
                    start < x.StartDate.AddMinutes(x.Training.DurationMins)
                    && end > x.StartDate);

            if (hasConflict)
                return BadRequest("Instructor already has training at this time.");

            session.StartDate = request.StartDate.Value;
        }

        if (request.Price.HasValue)
        {
            if (request.Price.Value < 0 || request.Price.Value > 100_000)
                return BadRequest("Invalid price.");

            session.Price = request.Price.Value;
        }

        if (request.InstructorId.HasValue)
        {
            var instructor = await db.Users
                .Where(x => x.IsDeleted == false)
                .FirstOrDefaultAsync(x => x.Id == request.InstructorId.Value);

            if (instructor is null)
                return NotFound("Instructor not found.");

            if (instructor.Role != UserRole.Instructor)
                return BadRequest("User is not an instructor.");

            session.InstructorId = request.InstructorId.Value;
        }

        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("user/{userId:guid}")]
    public async Task<IActionResult> DeleteUser(Guid userId)
    {
        var user = await db.Users
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();

        user.IsDeleted = true;
        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("instructor/{userId:guid}")]
    public async Task<IActionResult> DeleteInstructor(Guid userId)
    {
        var user = await db.Users
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();

        user.IsDeleted = true;

        var profile = await db.InstructorProfiles
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (profile != null)
            db.InstructorProfiles.Remove(profile);

        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("session/group")]
    public async Task<ActionResult<Guid>> CreateGroupSession(CreateGroupSessionRequest request)
    {
        if (request.StartDate <= DateTime.UtcNow)
            return BadRequest("Invalid date.");

        var instructor = await db.Users
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Id == request.InstructorId);

        if (instructor is null)
            return NotFound("Instructor not found.");

        if (instructor.Role != UserRole.Instructor)
            return BadRequest("User is not an instructor.");

        var training = await db.Trainings
            .FirstOrDefaultAsync(x => x.Id == request.TrainingId);

        if (training is null)
            return NotFound("Training not found.");

        var start = request.StartDate;
        var end = start.AddMinutes(training.DurationMins);

        var hasConflict = await db.TrainingSessions
            .Where(x => x.InstructorId == request.InstructorId)
            .AnyAsync(x =>
                start < x.StartDate.AddMinutes(x.Training.DurationMins)
                && end > x.StartDate);

        if (hasConflict)
            return BadRequest("Instructor already has training at this time.");

        var session = new TrainingSession
        {
            TrainingId = request.TrainingId,
            InstructorId = request.InstructorId,
            StartDate = request.StartDate,
            Price = request.Price,
        };

        db.TrainingSessions.Add(session);

        await db.SaveChangesAsync();

        return Ok(session.Id);
    }

    [HttpDelete("booking/{bookingId:guid}")]
    public async Task<IActionResult> CancelBooking(Guid bookingId)
    {
        var booking = await db.Bookings.FindAsync(bookingId);

        if (booking is null)
            return NotFound();

        db.Bookings.Remove(booking);
        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("session/{sessionId:guid}")]
    public async Task<IActionResult> DeleteSession(Guid sessionId)
    {
        var session = await db.TrainingSessions.FindAsync(sessionId);
        if (session is null) return NotFound();

        db.TrainingSessions.Remove(session);
        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("review/{reviewId:guid}")]
    public async Task<IActionResult> DeleteReview(Guid reviewId)
    {
        var review = await db.Reviews
            .FirstOrDefaultAsync(x => x.Id == reviewId);

        if (review is null) return NotFound();

        db.Reviews.Remove(review);
        await db.SaveChangesAsync();

        return Ok();
    }
}

public record CreateGroupSessionRequest(
    [Required] Guid TrainingId,
    [Required] Guid InstructorId,
    [Required] DateTime StartDate,
    [Required] [Range(0, 100_000)] decimal Price);

public record BookingUsersDto(
    [Required] Guid UserId,
    [Required] string UserName,
    [Required] PhoneNumber? PhoneNumber);

public record UserDto(
    Guid Id,
    string Fullname,
    string Email,
    string PhoneNumber,
    UserRole Role,
    Gender Gender,
    DateOnly BirthDate);

public record UpdateSessionRequest(
    DateTime? StartDate,
    decimal? Price,
    Guid? InstructorId);