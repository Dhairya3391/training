using System;
using System.Net;

namespace AppraisalPortal.Api
{
    /// <summary>Base API exception carrying an error code and HTTP status code.</summary>
    public class ApiException : Exception
    {
        public string Error { get; private set; }
        public int StatusCode { get; private set; }

        public ApiException(string error, string message, int statusCode) : base(message)
        {
            Error = error;
            StatusCode = statusCode;
        }
    }

    public class NotFoundException : ApiException
    {
        public NotFoundException(string message) : base("not_found", message, (int)HttpStatusCode.NotFound) { }
    }

    public class ValidationException : ApiException
    {
        public ValidationException(string message) : base("validation_failed", message, (int)HttpStatusCode.BadRequest) { }
    }

    public class ForbiddenException : ApiException
    {
        public ForbiddenException(string message) : base("forbidden", message, (int)HttpStatusCode.Forbidden) { }
    }
}
