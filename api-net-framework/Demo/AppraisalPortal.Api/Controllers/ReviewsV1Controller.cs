using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppraisalPortal.Api;

/// <summary>
/// Reviews API (v1): list + submit, persisted in the MySQL portal_reviews table.
/// Submit is authenticated and role allowed for any appraisal employee; list is
/// authenticated.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reviews")]
public class ReviewsV1Controller(PortalRepository repository) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll()
    {
        var reviews = await repository.GetReviewsAsync();
        return Ok(new { data = reviews, total = reviews.Count });
    }

    [HttpPost]
    [Authorize(Roles = "JuniorDeveloper,SeniorDeveloper,TeamLead,ProjectLead,Architect")]
    public async Task<IActionResult> Create([FromBody] ReviewCreateModel model)
    {
        var review = await repository.AddReviewAsync(new Review
        {
            FromUser = model.FromUser,
            ToUser = model.ToUser,
            Direction = model.Direction,
            Rating = model.Rating,
            Comment = model.Comment,
            Period = model.Period
        });

        return Created($"{Request.Path}/{review.Id}", review);
    }
}
