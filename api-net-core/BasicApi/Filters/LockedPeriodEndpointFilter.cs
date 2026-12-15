// Module: LockedPeriodEndpointFilter
// Purpose: rejects review submissions for locked periods.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using BasicApi.Models.DTO;
using BasicApi.Models.POCO;
using BasicApi.Services;

namespace BasicApi.Filters;

/// <summary>
/// Endpoint filter for POST /api/v1/reviews. The period rules are request
/// rules, so they belong in the filter pipeline, not in the handler body.
/// </summary>
public sealed class LockedPeriodEndpointFilter(PortalService portal) : IEndpointFilter
{

    /// <summary>
    /// Unknown period -> 400, locked period -> 409, otherwise continue.
    /// </summary>
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        if (context.Arguments.OfType<ReviewRequest>().FirstOrDefault() is not { } request)
        {
            return await next(context);
        }

        var period = portal.FindPeriod(request.Period);
        if (period is null)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Unknown review period",
                detail: $"Period '{request.Period}' does not exist.");
        }

        if (period.IsLocked)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Review period is locked",
                detail: $"Period '{request.Period}' cannot accept new reviews.");
        }

        return await next(context);
    }
}
