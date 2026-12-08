using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// V1 contributions API: list/create/get/update/delete + per-quarter summary.
    /// Reads are [Authorize]; mutations use built-in role authorization.
    /// </summary>
    [ApiVersion("1.0")]
    [RoutePrefix("api/v1/contributions")]
    public class ContributionsV1Controller : ApiController
    {
        private readonly CacheService _cache = new CacheService();
        private readonly PortalRepository _repository = new PortalRepository();

        [HttpGet]
        [Route("")]
        [Authorize]
        [HttpCache(DurationSeconds = 30)]
        public async Task<IHttpActionResult> GetAll(string developer = null, string quarter = null)
        {
            var contributions = await _repository.GetContributionsAsync().ConfigureAwait(false);

            if (developer != null)
            {
                contributions = contributions.FindAll(contribution => contribution.Developer == developer);
            }

            if (quarter != null)
            {
                contributions = contributions.FindAll(contribution => contribution.Quarter == quarter);
            }

            return Ok(contributions);
        }

        [HttpGet]
        [Route("{id:int}")]
        [Authorize]
        public async Task<IHttpActionResult> Get(int id)
        {
            var contribution = await _repository.GetContributionAsync(id).ConfigureAwait(false);
            if (contribution == null)
            {
                throw new NotFoundException("Contribution " + id + " was not found.");
            }

            return Ok(contribution);
        }

        [HttpPost]
        [Route("")]
        [Authorize(Roles = "JuniorDeveloper,SeniorDeveloper,TeamLead,ProjectLead,Architect")]
        public async Task<IHttpActionResult> Create([FromBody] ContributionCreateModel model)
        {
            var created = await _repository.AddContributionAsync(ToEntity(model)).ConfigureAwait(false);
            return Created(Request.RequestUri.AbsolutePath + "/" + created.Id, created);
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = "SeniorDeveloper,TeamLead,ProjectLead,Architect")]
        public async Task<IHttpActionResult> Update(int id, [FromBody] ContributionCreateModel model)
        {
            var contribution = await _repository.UpdateContributionAsync(id, ToEntity(model)).ConfigureAwait(false);

            if (contribution == null)
            {
                throw new NotFoundException("Contribution " + id + " was not found.");
            }

            return Ok(contribution);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "TeamLead,ProjectLead,Architect")]
        public async Task<IHttpActionResult> Delete(int id)
        {
            await _repository.DeleteContributionAsync(id).ConfigureAwait(false);
            return StatusCode(System.Net.HttpStatusCode.NoContent);
        }

        [HttpGet]
        [Route("summary")]
        [Authorize]
        [HttpCache(DurationSeconds = 15)]
        public async Task<IHttpActionResult> Summary()
        {
            var cached = await _cache.GetOrAddAsync(
                "contributions:summary",
                TimeSpan.FromSeconds(15),
                () => _repository.GetContributionsAsync()).ConfigureAwait(false);

            var response = Request.CreateResponse(HttpStatusCode.OK, cached.Value);
            response.Headers.Add("X-Cache", cached.FromCache ? "HIT" : "MISS");
            response.Headers.Add("X-Cache-Store", cached.Store);
            return ResponseMessage(response);
        }

        private static Contribution ToEntity(ContributionCreateModel model)
        {
            return new Contribution
            {
                Developer = model.Developer,
                Type = model.Type,
                Effort = model.Effort,
                WorkDate = model.WorkDate,
                Quarter = QuarterHelper.ToQuarter(model.WorkDate),
                EvidenceLink = model.EvidenceLink
            };
        }
    }
}
