using ClimbingWall.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[ApiController]
[Route("instructors")]
public class InstructorsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await db.InstructorProfiles
            .Select(x => new InstructorDto(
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

    [HttpGet("{id:guid}/reviews")]
    public async Task<IActionResult> Reviews(Guid id)
    {
        var result = await db.Reviews
            .Where(x => x.InstructorId == id)
            .Select(x => new ReviewDto(
                x.Author.Fullname,
                x.Rating,
                x.Comment,
                x.Date
            ))
            .ToListAsync();

        return Ok(result);
    }
}

public record InstructorDto(
    Guid Id,
    string Name,
    int ExperienceYears,
    double Rating);

public record ReviewDto(
    string Author,
    int Rating,
    string? Comment,
    DateTime Date);