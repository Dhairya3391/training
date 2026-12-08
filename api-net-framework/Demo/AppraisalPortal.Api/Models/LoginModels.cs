using System.ComponentModel.DataAnnotations;

namespace AppraisalPortal.Api
{
    /// <summary>Login request model for the demo users (jr/sr/tl/pl with password 'pass123').</summary>
    public class LoginModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public LoginModel()
        {
            Username = string.Empty;
            Password = string.Empty;
        }
    }

    /// <summary>Login response: issued JWT + role info for the Swagger Authorize button.</summary>
    public class LoginResponse
    {
        public string Token { get; set; }
        public int ExpiresInMinutes { get; set; }
        public string Role { get; set; }
        public string DisplayName { get; set; }

        public LoginResponse()
        {
            Token = string.Empty;
            Role = string.Empty;
            DisplayName = string.Empty;
        }
    }
}
