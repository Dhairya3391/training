using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Web API 2 exception filter (the Framework counterpart of Core's
    /// IExceptionHandler). Maps ApiException subclasses to status codes and turns
    /// anything else into a 500 - never leaking a stack trace.
    /// </summary>
    public class ApiExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            var exception = context.Exception;
            var statusCode = HttpStatusCode.InternalServerError;
            var error = "server_error";
            var message = "An unexpected error occurred while processing the request.";

            var apiException = exception as ApiException;
            if (apiException != null)
            {
                statusCode = (HttpStatusCode)apiException.StatusCode;
                error = apiException.Error;
                message = apiException.Message;
            }

            var traceId = Guid.NewGuid().ToString("N");
            Trace.TraceError("Unhandled exception. TraceId: {0}. {1}", traceId, exception);

            context.Response = context.Request.CreateResponse(statusCode, new ApiError
            {
                Error = error,
                Message = message,
                TraceId = traceId
            });
        }
    }
}
