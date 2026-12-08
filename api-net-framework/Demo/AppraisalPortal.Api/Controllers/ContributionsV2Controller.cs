using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// V2 contributions API: breaking change demo - response is a page envelope
    /// (data/page/pageSize/total) instead of a bare array.
    /// </summary>
    [ApiVersion("2.0")]
    [RoutePrefix("api/v2/contributions")]
    public class ContributionsV2Controller : ApiController
    {
        private readonly PortalRepository _repository = new PortalRepository();

        [HttpGet]
        [Route("")]
        [Authorize]
        public async Task<IHttpActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            var all = await _repository.GetContributionsAsync().ConfigureAwait(false);
            var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return Ok(new
            {
                data = items,
                page,
                pageSize,
                total = all.Count,
                version = "v2"
            });
        }
    }
}
