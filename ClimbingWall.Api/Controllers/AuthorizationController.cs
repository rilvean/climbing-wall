using System.ComponentModel.DataAnnotations;
using ClimbingWall.Api.Services;
using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Enums;
using ClimbingWall.Persistence.Models;
using ClimbingWall.Persistence.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthorizationController(AppDbContext db) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<Guid>> Register(RegisterRequest request)
    {
        var exists = await db.Users
            .Where(x => x.IsDeleted == false)
            .AnyAsync(x => x.Email == request.Email);

        if (exists)
            return BadRequest("User already exists");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Email = Email.Create(request.Email),
            PasswordHash = passwordHash,
            Role = UserRole.Client,
            Fullname = request.Fullname,
            PhoneNumber = PhoneNumber.Create(request.PhoneNumber),
            BirthDate = request.BirthDate,
            Gender = request.Gender,
        };

        db.Users.Add(user);

        await db.SaveChangesAsync();

        return Ok(user.Id);
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request,
        [FromServices] JwtProvider jwtProvider)
    {
        var user = await db.Users
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (user is null)
            return Unauthorized();

        var validPassword = BCrypt.Net.BCrypt.Verify(
            request.Password,
            user.PasswordHash);

        if (!validPassword) return Unauthorized();

        var token = jwtProvider.Generate(user);

        return Ok(new LoginResponse(token));
    }

    [HttpPost("register/instructor")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<Guid>> RegisterInstructor(RegisterInstructorRequest request)
    {
        var exists = await db.Users
            .Where(x => x.IsDeleted == false)
            .AnyAsync(x => x.Email == request.Email);

        if (exists)
            return BadRequest("User already exists");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Email = Email.Create(request.Email),
            PasswordHash = passwordHash,
            Role = UserRole.Instructor,
            Fullname = request.Fullname,
            PhoneNumber = PhoneNumber.Create(request.PhoneNumber),
            BirthDate = request.BirthDate,
            Gender = request.Gender,
        };

        var profile = new InstructorProfile()
        {
            User = user,
            Description = request.Description,
            EmploymentDate = request.EmploymentDate,
            PreviousExperienceYears = request.PreviousExperienceYears
        };

        db.InstructorProfiles.Add(profile);

        await db.SaveChangesAsync();

        return Ok(user.Id);
    }
}

public record RegisterRequest(
    [Required]
    [MaxLength(Email.MaxLength)]
    [RegularExpression(Email.Pattern)]
    string Email,
    [Required] string Password,
    [Required]
    [MaxLength(User.MaxNameLength)]
    string Fullname,
    [Required]
    [MaxLength(PhoneNumber.MaxLength)]
    [RegularExpression(PhoneNumber.Pattern)]
    string PhoneNumber,
    [Required] DateOnly BirthDate,
    [Required] Gender Gender);

public record RegisterInstructorRequest(
    [Required]
    [MaxLength(Email.MaxLength)]
    [RegularExpression(Email.Pattern)]
    string Email,
    [Required] string Password,
    [Required]
    [MaxLength(User.MaxNameLength)]
    string Fullname,
    [Required]
    [MaxLength(PhoneNumber.MaxLength)]
    [RegularExpression(PhoneNumber.Pattern)]
    string PhoneNumber,
    [Required] DateOnly BirthDate,
    [Required] Gender Gender,
    [Required] string Description,
    [Required] DateOnly EmploymentDate,
    [Required] int PreviousExperienceYears);

public record LoginRequest(
    [Required]
    [MaxLength(Email.MaxLength)]
    [RegularExpression(Email.Pattern)]
    string Email,
    [Required] string Password);

public record LoginResponse(string AccessToken);