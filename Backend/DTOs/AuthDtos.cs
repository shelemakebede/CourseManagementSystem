using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Api.DTOs;

public sealed class LoginRequest
{
    [Required]
    [StringLength(150)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(256, MinimumLength = 1)]
    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public sealed class ChangePasswordRequest
{
    [Required]
    [StringLength(256, MinimumLength = 1)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(256, MinimumLength = 10)]
    public string NewPassword { get; set; } = string.Empty;
}