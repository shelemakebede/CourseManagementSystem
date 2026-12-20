
using System.Security.Claims;
using CourseManagement.Api.Data;
using CourseManagement.Api.DTOs;
using CourseManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseManagement.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    ApplicationDbContext db,
    IPasswordService passwords,
    ITokenService tokens,
    IAuditService audit) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var user = await db.Users.SingleOrDefaultAsync(
            x => x.Username == request.Username || x.Email == request.Username);

        if (user == null ||
            !user.IsActive ||
            !passwords.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var role = await db.Roles
            .Where(x => x.RoleID == user.RoleID)
            .Select(x => x.RoleName)
            .SingleAsync();

        var tokenResult = tokens.Create(user, role);

        await audit.WriteAsync(
            User,
            "LOGIN",
            "Users",
            user.UserID.ToString(),
            "User signed in.",
            HttpContext);

        return Ok(new LoginResponse
        {
            AccessToken = tokenResult.AccessToken,
            Username = user.Username,
            Role = role,
            ExpiresAt = tokenResult.ExpiresAt
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await db.Users
            .Where(x => x.UserID == id)
            .Select(x => new
            {
                x.UserID,
                x.Username,
                x.Email,
                Role = x.Role.RoleName,
                x.IsActive
            })
            .SingleAsync();

        return Ok(user);
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        if (request.NewPassword.Length < 10)
        {
            return BadRequest(new
            {
                message = "New password must contain at least 10 characters."
            });
        }

        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Users.FindAsync(id);

        if (user == null ||
            !passwords.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(new { message = "Current password is incorrect." });
        }

        user.PasswordHash = passwords.Hash(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        await audit.WriteAsync(
            User,
            "CHANGE_PASSWORD",
            "Users",
            id.ToString(),
            "Password changed.",
            HttpContext);

        return NoContent();
    }
}
