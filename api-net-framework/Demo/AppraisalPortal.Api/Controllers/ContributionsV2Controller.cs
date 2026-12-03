using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppraisalPortal.Api;

/// <summary>
/// V2 contributions API: breaking change demo - response is a page envelope
/// (data/page/pageSize/total) instead of a bare array.
/// </summary>
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/contributions")]
public class ContributionsV2Controller(PortalRepository repository) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        var all = await repository.GetContributionsAsync();
        var start = (page - 1) * pageSize;
        var items = new List<Contribution>();

        for (var i = start; i < all.Count && items.Count < pageSize; i++)
        {
            items.Add(all[i]);
        }

        return Ok(new
        {
            data = items,
            page,
            pageSize,
            total = all.Count,
            version = "v2"
        });
    }
}
