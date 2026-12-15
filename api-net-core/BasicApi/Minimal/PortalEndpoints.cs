// Module: PortalEndpoints
// Purpose: maps contribution and review minimal API routes.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.Security.Claims;
using BasicApi.Filters;
using BasicApi.Models.DTO;
using BasicApi.Services;
using BasicApi.Settings;

namespace BasicApi.Minimal;

public static class PortalEndpoints
{
    public static IEndpointRouteBuilder MapPortalEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api/v1").RequireAuthorization();

        api.MapGet("/contributions", async (
            string? developer, string? quarter, PortalService portal, CancellationToken ct) =>
            Results.Ok(await portal.GetContributionsAsync(developer, quarter, ct)));

        api.MapGet("/contributions/{id:int:min(1)}", async (
            int id, PortalService portal, CancellationToken ct) =>
        {
            var contribution = await portal.FindContributionAsync(id, ct);
            return contribution is null ? Results.NotFound() : Results.Ok(contribution);
        });

        api.MapPost("/contributions", async (
            ContributionRequest request, ClaimsPrincipal user, PortalService portal, CancellationToken ct) =>
        {
            var contribution = await portal.AddContributionAsync(
                user.Identity!.Name!, request.Type!.Value, request.Effort,
                request.WorkDate!.Value, request.EvidenceLink, ct);
            return Results.Created($"/api/v1/contributions/{contribution.Id}", contribution);
        })
        .AddEndpointFilter<ValidationEndpointFilter<ContributionRequest>>()
        .RequireRateLimiting(RateLimits.Writes);

        api.MapDelete("/contributions/{id:int:min(1)}", async (
            int id, PortalService portal, CancellationToken ct) =>
            await portal.DeleteContributionAsync(id, ct)
                ? Results.NoContent()
                : Results.NotFound())
            .RequireAuthorization(Policies.Leads);

        api.MapGet("/reviews", async (PortalService portal, CancellationToken ct) =>
            Results.Ok(await portal.GetReviewsAsync(ct)));
        api.MapGet("/reviews/periods", (PortalService portal) => Results.Ok(portal.GetPeriods()));

        api.MapPost("/reviews", async (
            ReviewRequest request, ClaimsPrincipal user, PortalService portal, CancellationToken ct) =>
        {
            var reviewee = await portal.FindUserAsync(request.ToUser, ct);
            if (reviewee is null) return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Unknown reviewee");

            var review = await portal.AddReviewAsync(
                user.Identity!.Name!, reviewee.Username, request.Direction!.Value,
                request.Rating, request.Comment, request.Period, ct);
            return Results.Created($"/api/v1/reviews/{review.Id}", review);
        })
        .AddEndpointFilter<ValidationEndpointFilter<ReviewRequest>>()
        .AddEndpointFilter<LockedPeriodEndpointFilter>()
        .RequireRateLimiting(RateLimits.Writes);

        return app;
    }
}
