using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ClimbingWall.Persistence.Models;
using Microsoft.IdentityModel.Tokens;

namespace ClimbingWall.Api.Services;

public class JwtProvider(IConfiguration configuration)
{
    public string Generate(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
        };

        var signingKey = new SymmetricSecurityKey(
            Convert.FromBase64String(configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}