using System.ComponentModel.DataAnnotations;

namespace AppraisalPortal.Api;

/// <summary>Login request model for the demo users (jr/sr/tl/pl with password 'pass123').</summary>
public class LoginModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

/// <summary>Login response: issued JWT + role info for the Scalar Authorize button.</summary>
public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int ExpiresInMinutes { get; set; }
    public string Role { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
