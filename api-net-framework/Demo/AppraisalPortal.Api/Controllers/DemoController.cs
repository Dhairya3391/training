using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Demo endpoints used by the Postman/Swagger complete-demo run. Small on purpose
    /// so the whole demo (auth -> cache -> errors -> debugging) can be executed
    /// without the full portal.
    /// </summary>
    [ApiVersion("1.0")]
    [RoutePrefix("api/v1/demo")]
    public class DemoController : ApiController
    {
        private readonly CacheService _cache = new CacheService();

        [HttpGet]
        [Route("ping")]
        [AllowAnonymous]
        public IHttpActionResult Ping()
        {
            return Ok(new
            {
                message = "pong",
                build = DebugPlayground.BuildMode(),
                time = DateTime.UtcNow
            });
        }

        [HttpGet]
        [Route("created")]
        [Authorize]
        public IHttpActionResult CreatedDemo()
        {
            return Created(Request.RequestUri.AbsolutePath + "/42", new { id = 42 });
        }

        [HttpDelete]
        [Route("deleted")]
        [Authorize]
        public IHttpActionResult Deleted()
        {
            return StatusCode(HttpStatusCode.NoContent);
        }

        [HttpGet]
        [Route("error/not-found")]
        [AllowAnonymous]
        public IHttpActionResult ErrorNotFound()
        {
            throw new NotFoundException("Demo not-found error was thrown on purpose.");
        }

        [HttpGet]
        [Route("error/validation")]
        [AllowAnonymous]
        public IHttpActionResult ErrorValidation()
        {
            throw new ValidationException("Demo validation error was thrown on purpose.");
        }

        [HttpGet]
        [Route("error/server")]
        [AllowAnonymous]
        public IHttpActionResult ErrorServer()
        {
            throw new InvalidOperationException("Demo server error was thrown on purpose.");
        }

        [HttpGet]
        [Route("cors")]
        [AllowAnonymous]
        [EnableCors(origins: "http://localhost:3000", headers: "*", methods: "GET")]
        public IHttpActionResult Cors()
        {
            return Ok(new { origin = "http://localhost:3000", allowed = true });
        }

        [HttpGet]
        [Route("cache")]
        [AllowAnonymous]
        public IHttpActionResult Cache()
        {
            var result = _cache.GetOrAdd(
                "demo:cache:key",
                TimeSpan.FromSeconds(30),
                () => "hello-from-factory");

            var response = Request.CreateResponse(HttpStatusCode.OK, result.Value);
            response.Headers.Add("X-Cache", result.FromCache ? "HIT" : "MISS");
            response.Headers.Add("X-Cache-Store", result.Store);
            return ResponseMessage(response);
        }

        [HttpGet]
        [Route("debug")]
        [AllowAnonymous]
        public IHttpActionResult Debug()
        {
            return Ok(DebugPlayground.Snapshot(3));
        }
    }
}
