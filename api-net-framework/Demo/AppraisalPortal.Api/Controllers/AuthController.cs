using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppraisalPortal.Api;

/// <summary>
/// Login endpoint: validates against the MySQL portal_users table (jr/sr/tl/pl,
/// password 'pass123') and returns a signed JWT. JWT validation itself is done by
/// the JwtBearer middleware.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController(JwtTokenService tokenService, PortalRepository repository) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginModel model)
    {
        var user = await repository.FindUserByUsernameAsync(model.Username);
        if (user is null || !PasswordHasher.Verify(model.Password, user.PasswordHash))
        {
            return Unauthorized();
        }

        var token = tokenService.CreateToken(
            user.Username,
            user.DisplayName,
            user.Role.ToString(),
            user.Id,
            hours: 2);

        return Ok(new LoginResponse
        {
            Token = token,
            ExpiresInMinutes = 120,
            Role = user.Role.ToString(),
            DisplayName = user.DisplayName
        });
    }
}
