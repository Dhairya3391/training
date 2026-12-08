using System.Threading.Tasks;
using System.Web.Http;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Reviews API (v1): list + submit, persisted in the MySQL portal_reviews table.
    /// Submit is authenticated and role allowed for any appraisal employee; list is
    /// authenticated.
    /// </summary>
    [ApiVersion("1.0")]
    [RoutePrefix("api/v1/reviews")]
    public class ReviewsV1Controller : ApiController
    {
        private readonly PortalRepository _repository = new PortalRepository();

        [HttpGet]
        [Route("")]
        [Authorize]
        public async Task<IHttpActionResult> GetAll()
        {
            var reviews = await _repository.GetReviewsAsync().ConfigureAwait(false);
            return Ok(new { data = reviews, total = reviews.Count });
        }

        [HttpPost]
        [Route("")]
        [Authorize(Roles = "JuniorDeveloper,SeniorDeveloper,TeamLead,ProjectLead,Architect")]
        public async Task<IHttpActionResult> Create([FromBody] ReviewCreateModel model)
        {
            var review = await _repository.AddReviewAsync(new Review
            {
                FromUser = model.FromUser,
                ToUser = model.ToUser,
                Direction = model.Direction,
                Rating = model.Rating,
                Comment = model.Comment,
                Period = model.Period
            }).ConfigureAwait(false);

            return Created(Request.RequestUri.AbsolutePath + "/" + review.Id, review);
        }
    }
}
