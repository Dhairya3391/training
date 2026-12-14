// Module: portal minimal APIs
// Purpose: the contributions and reviews resources in MapGet/MapPost style.
// Description: binding, typed results, endpoint filters, rate limiting and
//   JWT policies all live here; the old MVC controllers for these two
//   resources were replaced by this group.
// Original Author: dhairya

using System.Security.Claims;
using BasicApi.Filters;
using BasicApi.Models.DTO;
using BasicApi.Models.POCO;
using BasicApi.Services;
using BasicApi.Settings;
using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Minimal;

/// <summary>
/// Minimal API endpoint group for the portal's two write-heavy resources.
/// Keeping them together makes the filter/limiter wiring easy to read.
/// </summary>
public static class PortalEndpoints
{
    #region Public Methods

    /// <summary>
    /// Maps /api/v1/contributions and /api/v1/reviews. Called from Program.cs
    /// after controllers so both routing styles share the same pipeline.
    /// </summary>
    public static IEndpointRouteBuilder MapPortalEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1")
            .WithTags("Portal (minimal API)");

        group.MapGet("/ping", () => Results.Ok(new { message = "pong", at = DateTimeOffset.UtcNow }))
            .WithName("Ping")
            .WithSummary("Anonymous minimal API probe.")
            .AllowAnonymous();

        group.MapGet("/contributions", async (
                [FromQuery] string? developer,
                [FromQuery] string? quarter,
                PortalService portal,
                CancellationToken cancellationToken) =>
                Results.Ok(await portal.GetContributionsAsync(developer, quarter, cancellationToken)))
            .WithName("GetContributions")
            .WithSummary("List contributions, optionally filtered by developer and quarter.")
            .RequireAuthorization();

        group.MapGet("/contributions/{id:int:min(1)}", async (
                int id,
                PortalService portal,
                CancellationToken cancellationToken) =>
            {
                var contribution = await portal.FindContributionAsync(id, cancellationToken);
                return contribution is null
                    ? Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Contribution not found",
                        detail: $"No contribution with id {id}.")
                    : Results.Ok(contribution);
            })
            .WithName("GetContribution")
            .RequireAuthorization();

        group.MapPost("/contributions", async (
                dtoContribution request,
                PortalService portal,
                CancellationToken cancellationToken) =>
            {
                var contribution = await portal.AddContributionAsync(
                    request.Developer.Trim(),
                    request.Type!.Value,
                    request.Effort,
                    request.WorkDate!.Value,
                    request.EvidenceLink,
                    cancellationToken);

                return Results.Created($"/api/v1/contributions/{contribution.Id}", contribution);
            })
            .WithName("CreateContribution")
            .WithSummary("Create a contribution. Validation runs in an endpoint filter.")
            .AddEndpointFilter<ValidationEndpointFilter<dtoContribution>>()
            .RequireAuthorization()
            .RequireRateLimiting(RateLimits.Writes);

        group.MapDelete("/contributions/{id:int:min(1)}", async (
                int id,
                PortalService portal,
                CancellationToken cancellationToken) =>
                await portal.DeleteContributionAsync(id, cancellationToken)
                    ? Results.NoContent()
                    : Results.Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Contribution not found",
                        detail: $"No contribution with id {id}."))
            .WithName("DeleteContribution")
            .RequireAuthorization(Policies.Leads);

        group.MapGet("/reviews", async (PortalService portal, CancellationToken cancellationToken) =>
                Results.Ok(await portal.GetReviewsAsync(cancellationToken)))
            .WithName("GetReviews")
            .RequireAuthorization();

        group.MapGet("/reviews/periods", (PortalService portal) =>
                Results.Ok(portal.GetPeriods()))
            .WithName("GetReviewPeriods")
            .RequireAuthorization();

        group.MapPost("/reviews", async (
                dtoReview request,
                ClaimsPrincipal user,
                PortalService portal,
                CancellationToken cancellationToken) =>
            {
                var toUser = await portal.FindUserAsync(request.ToUser, cancellationToken);
                if (toUser is null)
                {
                    return Results.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Unknown reviewee",
                        detail: $"User '{request.ToUser}' does not exist.");
                }

                var review = await portal.AddReviewAsync(
                    user.Identity!.Name!,
                    toUser.Username,
                    request.Direction!.Value,
                    request.Rating,
                    request.Comment,
                    request.Period,
                    cancellationToken);

                return Results.Created($"/api/v1/reviews/{review.Id}", review);
            })
            .WithName("CreateReview")
            .WithSummary("Submit a review. Locked or unknown periods are rejected by a filter.")
            .AddEndpointFilter<ValidationEndpointFilter<dtoReview>>()
            .AddEndpointFilter<LockedPeriodEndpointFilter>()
            .RequireAuthorization()
            .RequireRateLimiting(RateLimits.Writes);

        return app;
    }

    #endregion
}
