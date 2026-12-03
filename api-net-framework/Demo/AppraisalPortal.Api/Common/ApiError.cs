namespace AppraisalPortal.Api;

/// <summary>Standard error body returned by the exception handler and model validation.</summary>
public class ApiError
{
    public required string Error { get; init; }
    public required string Message { get; init; }
    public required string TraceId { get; init; }
}
