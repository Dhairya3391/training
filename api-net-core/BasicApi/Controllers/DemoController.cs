// Module: DemoController
// Purpose: seeds sample data in Development.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using BasicApi.DAL;
using BasicApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Controllers;

[ApiController]
[Route("api/v1/demo")]
[AllowAnonymous]
public sealed class DemoController(
    DALCategory categories,
    DALPortal portal,
    PortalService portalService,
    IHostEnvironment environment) : ControllerBase
{
    // Sample records are opt-in and available only in Development.
    [HttpPost("seed")]
    public async Task<IActionResult> Seed(CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment()) return NotFound();
        await categories.SeedDemoDataAsync(cancellationToken);
        var currentPeriod = portalService.GetPeriods().First(period => !period.IsLocked).Label;
        await portal.SeedDemoDataAsync(currentPeriod, cancellationToken);
        return Ok(new { message = "Demo data is ready. Demo account password: pass123." });
    }
}
