using BasicApi.Filters;
using BasicApi.Models;
using BasicApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BasicApi.Controllers;

[ApiController]
[Route("api/v1/reviews")]
[Authorize]
public sealed class ReviewsController(PortalService portal) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Review>> GetAll() => Ok(portal.GetReviews());

    [HttpGet("periods")]
    public ActionResult<List<ReviewPeriod>> GetPeriods() => Ok(portal.GetPeriods());

    [HttpPost]
    [ServiceFilter(typeof(LockedPeriodFilter))]
    [EnableRateLimiting(RateLimits.Writes)]
    public ActionResult<Review> Create(ReviewRequest request)
    {
        var toUser = portal.FindUser(request.ToUser);
        if (toUser is null)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Unknown reviewee",
                detail: $"User '{request.ToUser}' does not exist.");
        }

        var review = portal.AddReview(
            User.Identity!.Name!,
            toUser.Username,
            request.Direction!.Value,
            request.Rating,
            request.Comment,
            request.Period);

        return Created($"/api/v1/reviews/{review.Id}", review);
    }
}
