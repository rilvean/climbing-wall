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
            PhoneNumber = PhoneNumber.Create("0000000000"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
            Role = UserRole.Administrator,
            Gender = Gender.Unknown,
            BirthDate = new DateOnly(2000, 1, 1),
            IsDeleted = false
        };

        var instructor1 = new User
        {
            Fullname = "Instructor #1 John",
            Email = Email.Create("john@test.com"),
            PhoneNumber = PhoneNumber.Create("1111111111"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("hash"),
            Role = UserRole.Instructor,
            Gender = Gender.Male,
            BirthDate = new DateOnly(1990, 1, 1),
            IsDeleted = false
        };

        var instructor2 = new User
        {
            Fullname = "Instructor #2 Emma",
            Email = Email.Create("emma@test.com"),
            PhoneNumber = PhoneNumber.Create("2222222222"),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("hash"),
            Role = UserRole.Instructor,
            Gender = Gender.Female,
            BirthDate = new DateOnly(1995, 5, 10),
            IsDeleted = false
        };

        await db.Users.AddRangeAsync(admin, instructor1, instructor2);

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

        await db.InstructorProfiles.AddRangeAsync(profile1, profile2);


        var trainings = new List<Training>
        {
            new Training
            {
                Title = "Beginner Climbing", Description = "Basics of climbing", DurationMins = 90,
                TrainingType = TrainingType.Group
            },
            new Training
            {
                Title = "Advanced Bouldering", Description = "Hard bouldering techniques", DurationMins = 120,
                TrainingType = TrainingType.Group
            },
            new Training
            {
                Title = "Top Rope Safety", Description = "Safety and belay systems", DurationMins = 80,
                TrainingType = TrainingType.Group
            },
            new Training
            {
                Title = "Strength Training for Climbers", Description = "Physical preparation", DurationMins = 60,
                TrainingType = TrainingType.Group
            },
            new Training
            {
                Title = "Technique Masterclass", Description = "Body positioning and movement", DurationMins = 100,
                TrainingType = TrainingType.Group
            },
            new Training
            {
                Title = "Outdoor Climbing Basics", Description = "Climbing on natural rock", DurationMins = 150,
                TrainingType = TrainingType.Group
            }
        };

        await db.Trainings.AddRangeAsync(trainings);


        var sessions = new List<TrainingSession>();

        for (int i = 0; i < trainings.Count; i++)
        {
            var training = trainings[i];

            sessions.Add(new TrainingSession
            {
                Training = training,
                TrainingId = training.Id,
                InstructorId = (i % 2 == 0) ? instructor1.Id : instructor2.Id,
                StartDate = DateTime.UtcNow.AddDays(i + 1),
                Price = 20 + (i * 5)
            });
        }

        await db.TrainingSessions.AddRangeAsync(sessions);

        await db.SaveChangesAsync();
    }
}