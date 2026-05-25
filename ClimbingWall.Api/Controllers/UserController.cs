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
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == UserId);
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
        var session = await db.TrainingSessions.FindAsync(sessionId);
        if (session is null || !session.CanBooking)
            return BadRequest("Cannot book");

        var exists = await db.Bookings
            .AnyAsync(x => x.UserId == UserId && x.TrainingSessionId == sessionId);

        if (exists)
            return BadRequest("Already booked");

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
            .FirstOrDefaultAsync(x => x.UserId == UserId && x.TrainingSessionId == sessionId);

        if (booking is null)
            return NotFound();

        db.Bookings.Remove(booking);
        await db.SaveChangesAsync();

        return Ok();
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