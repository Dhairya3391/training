using System;
using System.Diagnostics;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Cross-cutting action logging. Registered globally in WebApiConfig rather than
    /// as an attribute. Request.Properties carries the stopwatch because filter
    /// instances are shared across requests.
    /// </summary>
    public class LoggingFilter : ActionFilterAttribute
    {
        private const string StopwatchKey = "LoggingFilter.Stopwatch";

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            actionContext.Request.Properties[StopwatchKey] = Stopwatch.StartNew();
        }

        public override void OnActionExecuted(HttpActionExecutedContext context)
        {
            var stopwatch = context.Request.Properties.ContainsKey(StopwatchKey)
                ? context.Request.Properties[StopwatchKey] as Stopwatch
                : null;

            if (stopwatch != null)
            {
                stopwatch.Stop();
            }

            var statusCode = context.Response == null ? 0 : (int)context.Response.StatusCode;
            Trace.TraceInformation("Action {0} -> {1} in {2:0.00}ms",
                context.ActionContext.ActionDescriptor.ActionName,
                statusCode,
                stopwatch == null ? 0 : stopwatch.Elapsed.TotalMilliseconds);
        }
    }
}
