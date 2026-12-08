using System.Net;
using System.Web.Http;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Friendly redirects around Swagger UI. The Core demo kept similar redirects
    /// after moving from Swashbuckle to Scalar; here Swashbuckle is the real docs host.
    /// </summary>
    [RoutePrefix("")]
    public class DocsController : ApiController
    {
        [HttpGet]
        [Route("")]
        public IHttpActionResult Root()
        {
            return Redirect("swagger");
        }

        [HttpGet]
        [Route("swagger")]
        public IHttpActionResult Swagger()
        {
            return Redirect("swagger/ui/index");
        }

        [HttpGet]
        [Route("swagger.html")]
        public IHttpActionResult SwaggerHtml()
        {
            return Redirect("swagger/ui/index");
        }

        [HttpGet]
        [Route("favicon.ico")]
        public IHttpActionResult Favicon()
        {
            return StatusCode(HttpStatusCode.NoContent);
        }
    }
}
