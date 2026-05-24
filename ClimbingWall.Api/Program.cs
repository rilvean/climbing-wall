using System.Text.Json.Serialization;
using ClimbingWall.Api.Extensions;
using ClimbingWall.Api.Middlewares;
using ClimbingWall.Api.Services;
using ClimbingWall.Api.Shared;
using ClimbingWall.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApiConfigured();

builder.Services.AddScoped<ExceptionMiddleware>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthenticationConfigured(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services.AddSingleton<JwtProvider>();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // db.Database.EnsureDeleted();
    await db.Database.MigrateAsync();

    await DbSeeder.SeedAsync(db);
}

app.Run();