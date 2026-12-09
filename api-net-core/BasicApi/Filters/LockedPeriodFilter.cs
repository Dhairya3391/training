using BasicApi.Models;
using BasicApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BasicApi.Filters;

/// <summary>Action filter: blocks reviews for unknown or locked review periods.</summary>
public sealed class LockedPeriodFilter(PortalService portal) : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments.Values.OfType<ReviewRequest>().FirstOrDefault() is not { } request)
        {
            return;
        }

        var period = portal.FindPeriod(request.Period);
        if (period is null)
        {
            context.Result = Problem(
                StatusCodes.Status400BadRequest,
                "Unknown review period",
                $"Period '{request.Period}' does not exist.");
            return;
        }

        if (period.IsLocked)
        {
            context.Result = Problem(
                StatusCodes.Status409Conflict,
                "Review period is locked",
                $"Period '{request.Period}' cannot accept new reviews.");
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }

    private static ObjectResult Problem(int status, string title, string detail) =>
        new(new ProblemDetails { Status = status, Title = title, Detail = detail }) { StatusCode = status };
}
