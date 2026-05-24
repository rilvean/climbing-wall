using ClimbingWall.Persistence;
using ClimbingWall.Persistence.Enums;
using ClimbingWall.Persistence.Models;
using ClimbingWall.Persistence.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace ClimbingWall.Api.Shared;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
            return;

        var admin = new User
        {
            Fullname = "admin",
            Email = Email.Create("admin@admin.admin"),
            PhoneNumber = PhoneNumber.Create("9999999999"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
            Role = UserRole.Administrator,
            Gender = Gender.Unknown,
            BirthDate = new DateOnly(2000, 1, 1),
            IsDeleted = false
        };

        var instructor1 = new User
        {
            Fullname = "John Instructor",
            Email = Email.Create("john@test.com"),
            PhoneNumber = PhoneNumber.Create("1234567890"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("hash"),
            Role = UserRole.Instructor,
            Gender = Gender.Male,
            BirthDate = new DateOnly(1990, 1, 1),
            IsDeleted = false
        };

        var instructor2 = new User
        {
            Fullname = "Emma Climber",
            Email = Email.Create("emma@test.com"),
            PhoneNumber = PhoneNumber.Create("1111111111"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("hash"),
            Role = UserRole.Instructor,
            Gender = Gender.Female,
            BirthDate = new DateOnly(1995, 5, 10),
            IsDeleted = false
        };

        var client1 = new User
        {
            Fullname = "Alice Client",
            Email = Email.Create("alice@test.com"),
            PhoneNumber = PhoneNumber.Create("2222222222"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("hash"),
            Role = UserRole.Client,
            Gender = Gender.Female,
            BirthDate = new DateOnly(2000, 3, 15),
            IsDeleted = false
        };

        var client2 = new User
        {
            Fullname = "Bob Client",
            Email = Email.Create("bob@test.com"),
            PhoneNumber = PhoneNumber.Create("3333333333"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("hash"),
            Role = UserRole.Client,
            Gender = Gender.Male,
            BirthDate = new DateOnly(1999, 8, 20),
            IsDeleted = false
        };

        await db.Users.AddRangeAsync(
            admin,
            instructor1,
            instructor2,
            client1,
            client2);

        var profile1 = new InstructorProfile
        {
            UserId = instructor1.Id,
            Description = "Experienced climbing instructor",
            EmploymentDate = new DateOnly(2018, 1, 1),
            PreviousExperienceYears = 3,
            User = instructor1
        };

        var profile2 = new InstructorProfile
        {
            UserId = instructor2.Id,
            Description = "Bouldering specialist",
            EmploymentDate = new DateOnly(2020, 6, 1),
            PreviousExperienceYears = 2,
            User = instructor2
        };

        await db.InstructorProfiles.AddRangeAsync(
            profile1,
            profile2);

        var training1 = new Training
        {
            Title = "Beginner Climbing",
            Description = "Basic climbing techniques",
            DurationMins = 90,
            TrainingType = TrainingType.Group
        };

        var training2 = new Training
        {
            Title = "Advanced Bouldering",
            Description = "Advanced bouldering session",
            DurationMins = 120,
            TrainingType = TrainingType.Individual
        };

        await db.Trainings.AddRangeAsync(
            training1,
            training2);

        var session1 = new TrainingSession
        {
            TrainingId = training1.Id,
            InstructorId = instructor1.Id,
            StartDate = DateTime.UtcNow.AddDays(2),
            Price = 25,
            CanBooking = true,
            Training = training1
        };

        var session2 = new TrainingSession
        {
            TrainingId = training2.Id,
            InstructorId = instructor2.Id,
            StartDate = DateTime.UtcNow.AddDays(5),
            Price = 40,
            CanBooking = true,
            Training = training2
        };

        await db.TrainingSessions.AddRangeAsync(
            session1,
            session2);

        var booking1 = new Booking
        {
            UserId = client1.Id,
            TrainingSessionId = session1.Id,
            Status = BookingStatus.Upcoming
        };

        var booking2 = new Booking
        {
            UserId = client2.Id,
            TrainingSessionId = session1.Id,
            Status = BookingStatus.Upcoming
        };

        var booking3 = new Booking
        {
            UserId = client1.Id,
            TrainingSessionId = session2.Id,
            Status = BookingStatus.Upcoming
        };

        await db.Bookings.AddRangeAsync(
            booking1,
            booking2,
            booking3);

        var review1 = new Review
        {
            InstructorId = instructor1.Id,
            AuthorId = client1.Id,
            Rating = 5,
            Comment = "Amazing instructor!",
            Date = DateTime.UtcNow,
            Instructor = instructor1,
            Author = client1
        };

        var review2 = new Review
        {
            InstructorId = instructor1.Id,
            AuthorId = client2.Id,
            Rating = 4,
            Comment = "Very helpful",
            Date = DateTime.UtcNow,
            Instructor = instructor1,
            Author = client2
        };

        var review3 = new Review
        {
            InstructorId = instructor2.Id,
            AuthorId = client1.Id,
            Rating = 5,
            Comment = "Excellent training",
            Date = DateTime.UtcNow,
            Instructor = instructor2,
            Author = client1
        };

        await db.Reviews.AddRangeAsync(
            review1,
            review2,
            review3);

        await db.SaveChangesAsync();
    }
}