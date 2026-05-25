using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Enums;
using ClimbingWall.Persistence.Models;
using ClimbingWall.Persistence.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[ApiController]
[Route("user")]
[Authorize(Roles = "Client")]
public class UserController(AppDbContext db) : ControllerBase
{
    private Guid UserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPatch("profile")]
    public async Task<IActionResult> UpdateProfile(UpdateProfileRequest request)
    {
        var user = await db.Users
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Id == UserId);
        if (user is null) return NotFound();

        if (request.Fullname != null)
            user.Fullname = request.Fullname;

        if (request.PhoneNumber != null)
            user.PhoneNumber = PhoneNumber.Create(request.PhoneNumber);

        if (request.Email != null)
            user.Email = Email.Create(request.Email);

        if (request.Gender.HasValue)
            user.Gender = request.Gender.Value;

        if (request.BirthDate.HasValue)
            user.BirthDate = request.BirthDate.Value;

        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("book/{sessionId:guid}")]
    public async Task<IActionResult> Book(Guid sessionId)
    {
        var session = await db.TrainingSessions
            .AsNoTracking()
            .Where(x => x.Id == sessionId)
            .Select(x => new
            {
                x.Id,
                x.StartDate,
                x.CanBooking,
                x.Training.TrainingType,
                x.Training.DurationMins
            })
            .FirstOrDefaultAsync();

        if (session is null || !session.CanBooking)
            return BadRequest("Cannot book.");

        var endDate = session.StartDate
            .AddMinutes(session.DurationMins);

        if (endDate <= DateTime.UtcNow)
            return BadRequest("Session already ended.");

        var exists = await db.Bookings
            .AsNoTracking()
            .AnyAsync(x =>
                x.UserId == UserId &&
                x.TrainingSessionId == sessionId);

        if (exists)
            return BadRequest("Already booked.");

        var hasConflict = await db.Bookings
            .AsNoTracking()
            .Where(x => x.UserId == UserId)
            .AnyAsync(x =>
                session.StartDate <
                x.TrainingSession.StartDate
                    .AddMinutes(x.TrainingSession.Training.DurationMins)
                &&
                endDate >
                x.TrainingSession.StartDate);

        if (hasConflict)
            return BadRequest("Training time conflict.");

        if (session.TrainingType == TrainingType.Individual)
        {
            var hasBooking = await db.Bookings
                .AsNoTracking()
                .AnyAsync(x => x.TrainingSessionId == sessionId);

            if (hasBooking)
                return BadRequest("Session already booked.");
        }

        db.Bookings.Add(new Booking
        {
            UserId = UserId,
            TrainingSessionId = sessionId
        });

        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("book/{sessionId:guid}")]
    public async Task<IActionResult> CancelBooking(Guid sessionId)
    {
        var booking = await db.Bookings
            .Where(x =>
                x.UserId == UserId &&
                x.TrainingSessionId == sessionId)
            .Select(x => new
            {
                Booking = x,
                x.TrainingSession.StartDate,
                x.TrainingSession.Training.DurationMins
            })
            .FirstOrDefaultAsync();

        if (booking is null)
            return NotFound();

        var endDate = booking.StartDate
            .AddMinutes(booking.DurationMins);

        if (endDate <= DateTime.UtcNow)
            return BadRequest("Session already ended.");

        db.Bookings.Remove(booking.Booking);

        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("review")]
    public async Task<IActionResult> AddReview(AddReviewRequest request)
    {
        var exists = await db.Reviews
            .AnyAsync(x => x.InstructorId == request.InstructorId && x.AuthorId == UserId);

        if (exists)
            return BadRequest("Already reviewed");

        db.Reviews.Add(new Review
        {
            InstructorId = request.InstructorId,
            AuthorId = UserId,
            Rating = request.Rating,
            Comment = request.Comment
        });

        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("review/{instructorId:guid}")]
    public async Task<IActionResult> DeleteReview(Guid instructorId)
    {
        var review = await db.Reviews
            .FirstOrDefaultAsync(x => x.InstructorId == instructorId && x.AuthorId == UserId);

        if (review is null)
            return NotFound();

        db.Reviews.Remove(review);
        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileDto>> GetProfile()
    {
        var user = await db.Users
            .AsNoTracking()
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Id == UserId);

        if (user is null)
            return NotFound();

        return Ok(new UserProfileDto(
            user.Id,
            user.Fullname,
            user.Email.Value,
            user.PhoneNumber?.Value,
            user.Gender,
            user.BirthDate));
    }

    [HttpGet("bookings")]
    public async Task<ActionResult<List<TrainingScheduleDto>>> GetBookings()
    {
        return await db.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == UserId)
            .Select(b => b.TrainingSession)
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
                        .Where(u =>
                            u.IsDeleted == false
                            && u.Id == ts.InstructorId)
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
                db.Bookings.Count(x => x.TrainingSessionId == ts.Id)
            ))
            .ToListAsync();
    }

    [HttpGet("bookings/history")]
    public async Task<ActionResult<List<TrainingScheduleDto>>> GetBookingsHistory()
    {
        return await db.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == UserId)
            .Select(b => b.TrainingSession)
            .Where(ts => ts.StartDate.AddMinutes(ts.Training.DurationMins) <= DateTime.UtcNow)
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
                        .Where(u =>
                            u.IsDeleted == false
                            && u.Id == ts.InstructorId)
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
                db.Bookings.Count(x => x.TrainingSessionId == ts.Id)
            ))
            .ToListAsync();
    }
}

public record UpdateProfileRequest(
    string? Fullname,
    string? PhoneNumber,
    string? Email,
    Gender? Gender,
    DateOnly? BirthDate);

public record AddReviewRequest(
    [Required] Guid InstructorId,
    [Required] [Range(0, 5)] int Rating,
    [MaxLength(Review.CommentMaxLength)] string? Comment);

public record UserProfileDto(
    Guid Id,
    string Fullname,
    string Email,
    string? PhoneNumber,
    Gender Gender,
    DateOnly BirthDate);