using System.ComponentModel.DataAnnotations;
using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = "Administrator")]
public class AdminController(AppDbContext db) : ControllerBase
{
    [HttpGet("session/{sessionId:guid}/bookings")]
    public async Task<IActionResult> GetBookings(Guid sessionId)
    {
        var result = await db.Bookings
            .Where(x => x.TrainingSessionId == sessionId)
            .Select(x => new BookingUsersDto(
                x.UserId,
                db.Users
                    .Where(u => u.Id == x.UserId)
                    .Select(u => u.Fullname)
                    .FirstOrDefault() ?? string.Empty
            ))
            .ToListAsync();

        return Ok(result);
    }

    [HttpDelete("user/{userId:guid}")]
    public async Task<IActionResult> DeleteUser(Guid userId)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user is null) return NotFound();

        user.IsDeleted = true;
        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("instructor/{userId:guid}")]
    public async Task<IActionResult> DeleteInstructor(Guid userId)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == userId);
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
    public async Task<IActionResult> CreateGroupSession(CreateSessionRequest request)
    {
        var session = new TrainingSession
        {
            TrainingId = request.TrainingId,
            InstructorId = null,
            StartDate = request.StartDate,
            Price = request.Price,
            CanBooking = true
        };

        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        return Ok(session.Id);
    }

    [HttpDelete("booking")]
    public async Task<IActionResult> CancelBooking(AdminCancelBookingRequest request)
    {
        var booking = await db.Bookings
            .FirstOrDefaultAsync(x =>
                x.UserId == request.UserId &&
                x.TrainingSessionId == request.SessionId);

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

    [HttpDelete("review/{instructorId:guid}/{authorId:guid}")]
    public async Task<IActionResult> DeleteReview(Guid instructorId, Guid authorId)
    {
        var review = await db.Reviews
            .FirstOrDefaultAsync(x =>
                x.InstructorId == instructorId &&
                x.AuthorId == authorId);

        if (review is null) return NotFound();

        db.Reviews.Remove(review);
        await db.SaveChangesAsync();

        return Ok();
    }
}

public record BookingUsersDto(
    [Required] Guid Id,
    [Required] string UserName);

public record AdminCancelBookingRequest(
    [Required] Guid UserId,
    [Required] Guid SessionId);