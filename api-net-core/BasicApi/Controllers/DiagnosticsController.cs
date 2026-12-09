using BasicApi.Models;
using BasicApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Controllers;

[ApiController]
[Route("api/v1/diagnostics")]
[AllowAnonymous]
public sealed class DiagnosticsController(
    TransientProbe first,
    TransientProbe second,
    ScopedProbe scoped,
    SingletonProbe singleton) : ControllerBase
{
    [HttpGet("lifetimes")]
    public ActionResult<LifetimeResponse> Lifetimes() =>
        Ok(new LifetimeResponse(new[] { first.Id, second.Id }, scoped.Id, singleton.Id));
}
