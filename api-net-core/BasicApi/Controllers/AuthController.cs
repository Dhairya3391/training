using BasicApi.Models.DTO;
using BasicApi.Models.POCO;
using BasicApi.Settings;
using BasicApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BasicApi.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(TokenService tokens) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> Login(dtoLogin request, CancellationToken cancellationToken)
    {
        var response = await tokens.LoginAsync(request.Username, request.Password, cancellationToken);
        return response is null
            ? Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid credentials",
                detail: "Demo users: jr, sr, tl, pl — password 'pass123'.")
            : Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<MeResponse> Me() =>
        Ok(new MeResponse(
            User.Identity?.Name ?? "",
            User.FindFirst("displayName")?.Value ?? "",
            User.FindFirst("role")?.Value ?? ""));
}
