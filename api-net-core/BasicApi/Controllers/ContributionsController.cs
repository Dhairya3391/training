using BasicApi.Models;
using BasicApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BasicApi.Controllers;

[ApiController]
[Route("api/v1/contributions")]
[Authorize]
public sealed class ContributionsController(PortalService portal) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Contribution>> GetAll(string? developer, string? quarter) =>
        Ok(portal.GetContributions(developer, quarter));

    [HttpGet("{id:int}")]
    public ActionResult<Contribution> Get(int id) =>
        portal.FindContribution(id) is { } contribution ? Ok(contribution) : NotFoundProblem(id);

    [HttpPost]
    [EnableRateLimiting(RateLimits.Writes)]
    public ActionResult<Contribution> Create(ContributionRequest request)
    {
        var contribution = portal.AddContribution(
            request.Developer.Trim(),
            request.Type!.Value,
            request.Effort,
            request.WorkDate!.Value,
            request.EvidenceLink);

        return CreatedAtAction(nameof(Get), new { id = contribution.Id }, contribution);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.Leads)]
    public IActionResult Delete(int id) =>
        portal.DeleteContribution(id) ? NoContent() : NotFoundProblem(id);

    private ObjectResult NotFoundProblem(int id) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Contribution not found",
            detail: $"No contribution with id {id}.");
}
