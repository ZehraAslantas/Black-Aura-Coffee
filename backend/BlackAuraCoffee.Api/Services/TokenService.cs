using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BlackAuraCoffee.Api.Entities;
using BlackAuraCoffee.Api.Entities.Enums;
using BlackAuraCoffee.Api.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace BlackAuraCoffee.Api.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAt) CreateToken(User user)
    {
        var jwt = _configuration.GetSection("Jwt");

        var expiresAt = user.Role == UserRole.Musteri
            ? DateTime.UtcNow.AddDays(jwt.GetValue<int>("CustomerExpiresDays"))
            : DateTime.UtcNow.AddHours(jwt.GetValue<int>("StaffExpiresHours"));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FirstName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}