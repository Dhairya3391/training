// Module: ValidationEndpointFilter
// Purpose: validates minimal API request models.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;

namespace BasicApi.Filters;

/// <summary>
/// Endpoint filter that validates the first argument of type T. The endpoint
/// still receives the same bound object; this only short-circuits bad input.
/// </summary>
/// <typeparam name="T">Request DTO type, e.g. ContributionRequest.</typeparam>
public sealed class ValidationEndpointFilter<T> : IEndpointFilter where T : class
{

    /// <summary>
    /// Runs before the endpoint. Invalid input returns 400 with field errors;
    /// valid input continues down the filter pipeline.
    /// </summary>
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var argument = context.Arguments.OfType<T>().FirstOrDefault();
        if (argument is null)
        {
            return await next(context);
        }

        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(
            argument,
            new ValidationContext(argument),
            results,
            validateAllProperties: true))
        {
            return await next(context);
        }

        var errors = results
            .GroupBy(result => result.MemberNames.FirstOrDefault() ?? "request")
            .ToDictionary(
                group => group.Key,
                group => group.Select(result => result.ErrorMessage ?? "Invalid value.").ToArray());

        return Results.ValidationProblem(errors);
    }
}
