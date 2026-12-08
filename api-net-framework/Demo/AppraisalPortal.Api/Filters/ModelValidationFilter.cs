using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Web API 2 has no [ApiController] short-circuit: model binding fills
    /// ModelState but still calls the action. This global action filter returns the
    /// demo's { error, message, traceId } body for invalid models instead.
    /// </summary>
    public class ModelValidationFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            if (actionContext.ModelState.IsValid)
            {
                return;
            }

            var errors = actionContext.ModelState.Values
                .SelectMany(entry => entry.Errors)
                .Select(item => string.IsNullOrWhiteSpace(item.ErrorMessage)
                    ? (item.Exception == null ? "Invalid value." : item.Exception.Message)
                    : item.ErrorMessage)
                .Where(message => !string.IsNullOrWhiteSpace(message));

            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.BadRequest,
                new ApiError
                {
                    Error = "validation_failed",
                    Message = "Request validation failed: " + string.Join("; ", errors),
                    TraceId = Guid.NewGuid().ToString("N")
                });
        }
    }
}
