using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppraisalPortal.Api;

/// <summary>
/// V1 contributions API: list/create/get/update/delete + per-quarter summary.
/// Reads are [Authorize]; mutations use built-in role authorization.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contributions")]
public class ContributionsV1Controller(CacheService cache, PortalRepository repository) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [HttpCache(DurationSeconds = 30)]
    public async Task<ActionResult<List<Contribution>>> GetAll(string? developer = null, string? quarter = null)
    {
        var contributions = await repository.GetContributionsAsync();
        var list = contributions;

        if (developer is not null)
        {
            list = list.FindAll(contribution => contribution.Developer == developer);
        }

        if (quarter is not null)
        {
            list = list.FindAll(contribution => contribution.Quarter == quarter);
        }

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<Contribution>> Get(int id)
    {
        var contribution = await repository.GetContributionAsync(id);
        if (contribution is null)
        {
            throw new NotFoundException($"Contribution {id} was not found.");
        }

        return Ok(contribution);
    }

    [HttpPost]
    [Authorize(Roles = "JuniorDeveloper,SeniorDeveloper,TeamLead,ProjectLead,Architect")]
    public async Task<ActionResult<Contribution>> Create([FromBody] ContributionCreateModel model)
    {
        var contribution = new Contribution
        {
            Developer = model.Developer,
            Type = model.Type,
            Effort = model.Effort,
            WorkDate = model.WorkDate,
            Quarter = QuarterHelper.ToQuarter(model.WorkDate),
            EvidenceLink = model.EvidenceLink
        };

        var created = await repository.AddContributionAsync(contribution);
        return Created($"{Request.Path}/{created.Id}", created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "SeniorDeveloper,TeamLead,ProjectLead,Architect")]
    public async Task<ActionResult<Contribution>> Update(int id, [FromBody] ContributionCreateModel model)
    {
        var contribution = await repository.UpdateContributionAsync(id, new Contribution
        {
            Developer = model.Developer,
            Type = model.Type,
            Effort = model.Effort,
            WorkDate = model.WorkDate,
            Quarter = QuarterHelper.ToQuarter(model.WorkDate),
            EvidenceLink = model.EvidenceLink
        });

        if (contribution is null)
        {
            throw new NotFoundException($"Contribution {id} was not found.");
        }

        return Ok(contribution);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "TeamLead,ProjectLead,Architect")]
    public async Task<IActionResult> Delete(int id)
    {
        await repository.DeleteContributionAsync(id);
        return NoContent();
    }

    [HttpGet("summary")]
    [Authorize]
    [HttpCache(DurationSeconds = 15)]
    public async Task<ActionResult<List<Contribution>>> Summary()
    {
        var cached = await cache.GetOrAddAsync(
            "contributions:summary",
            TimeSpan.FromSeconds(15),
            () => repository.GetContributionsAsync());

        Response.Headers["X-Cache"] = cached.FromCache ? "HIT" : "MISS";
        Response.Headers["X-Cache-Store"] = cached.Store;
        return Ok(cached.Value);
    }
}
