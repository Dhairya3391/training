using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AppraisalPortal.Api;

/// <summary>
/// Demo endpoints used by the Postman/Scalar complete-demo run. Small on purpose so the
/// whole demo (auth -> cache -> errors -> debugging) can be executed without the full portal.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/demo")]
public class DemoController(CacheService cache) : ControllerBase
{
    [HttpGet("ping")]
    [AllowAnonymous]
    public IActionResult Ping()
    {
        return Ok(new
        {
            message = "pong",
            build = DebugPlayground.BuildMode(),
            time = DateTime.UtcNow
        });
    }

    [HttpGet("created")]
    [Authorize]
    public IActionResult CreatedDemo()
    {
        return Created($"{Request.Path}/42", new { id = 42 });
    }

    [HttpDelete("deleted")]
    [Authorize]
    public IActionResult Deleted()
    {
        return NoContent();
    }

    [HttpGet("error/not-found")]
    [AllowAnonymous]
    public IActionResult ErrorNotFound()
    {
        throw new NotFoundException("Demo not-found error was thrown on purpose.");
    }

    [HttpGet("error/validation")]
    [AllowAnonymous]
    public IActionResult ErrorValidation()
    {
        throw new ValidationException("Demo validation error was thrown on purpose.");
    }

    [HttpGet("error/server")]
    [AllowAnonymous]
    public IActionResult ErrorServer()
    {
        throw new InvalidOperationException("Demo server error was thrown on purpose.");
    }

    [HttpGet("cors")]
    [AllowAnonymous]
    [EnableCors("DemoCors")]
    public IActionResult Cors()
    {
        return Ok(new { origin = "http://localhost:3000", allowed = true });
    }

    [HttpGet("cache")]
    [AllowAnonymous]
    public IActionResult Cache()
    {
        var result = cache.GetOrAdd(
            "demo:cache:key",
            TimeSpan.FromSeconds(30),
            () => "hello-from-factory");

        Response.Headers["X-Cache"] = result.FromCache ? "HIT" : "MISS";
        Response.Headers["X-Cache-Store"] = result.Store;
        return new JsonResult(result.Value);
    }

    [HttpGet("debug")]
    [AllowAnonymous]
    public IActionResult Debug()
    {
        return Ok(DebugPlayground.Snapshot(3));
    }
}
