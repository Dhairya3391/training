// Module: AuthController
// Purpose: handles login and current-user requests.
// Description: part of the appraisal portal API.
// Original Author: dhairya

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
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await tokens.LoginAsync(request.Username, request.Password, cancellationToken);
        return response is null
            ? Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid username or password")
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
