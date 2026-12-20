
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CourseManagement.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace CourseManagement.Api.Services;

public interface ITokenService
{
    (string AccessToken, DateTime ExpiresAt) Create(User user, string role);
}

public sealed class TokenService(IConfiguration config) : ITokenService
{
    public (string AccessToken, DateTime ExpiresAt) Create(User user, string role)
    {
        var jwtKey = config["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key is not configured.");

        var issuer = config["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT issuer is not configured.");

        var audience = config["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT audience is not configured.");

        var expiryMinutes = int.TryParse(config["Jwt:ExpiryMinutes"], out var minutes)
            && minutes > 0 ? minutes : 60;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, role)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return (accessToken, expiresAt);
    }
}
