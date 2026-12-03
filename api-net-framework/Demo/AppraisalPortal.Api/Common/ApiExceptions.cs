namespace AppraisalPortal.Api;

/// <summary>Base API exception carrying an error code and HTTP status code.</summary>
public class ApiException(string error, string message, int statusCode) : Exception(message)
{
    public string Error { get; } = error;
    public int StatusCode { get; } = statusCode;
}

public class NotFoundException(string message)
    : ApiException("not_found", message, StatusCodes.Status404NotFound);

public class ValidationException(string message)
    : ApiException("validation_failed", message, StatusCodes.Status400BadRequest);

public class ForbiddenException(string message)
    : ApiException("forbidden", message, StatusCodes.Status403Forbidden);
