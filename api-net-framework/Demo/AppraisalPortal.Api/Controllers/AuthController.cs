using System.Threading.Tasks;
using System.Web.Http;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Login endpoint: validates against the MySQL portal_users table (jr/sr/tl/pl,
    /// password 'pass123') and returns a signed JWT. JWT validation itself is done by
    /// the OWIN JwtBearer middleware in Startup.cs.
    /// </summary>
    [ApiVersion("1.0")]
    [RoutePrefix("api/v1/auth")]
    public class AuthController : ApiController
    {
        private readonly JwtTokenService _tokenService = new JwtTokenService();
        private readonly PortalRepository _repository = new PortalRepository();

        [HttpPost]
        [Route("login")]
        [AllowAnonymous]
        public async Task<IHttpActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _repository.FindUserByUsernameAsync(model.Username).ConfigureAwait(false);
            if (user == null || !PasswordHasher.Verify(model.Password, user.PasswordHash))
            {
                return Unauthorized();
            }

            var token = _tokenService.CreateToken(
                user.Username,
                user.DisplayName,
                user.Role.ToString(),
                user.Id,
                hours: 2);

            return Ok(new LoginResponse
            {
                Token = token,
                ExpiresInMinutes = 120,
                Role = user.Role.ToString(),
                DisplayName = user.DisplayName
            });
        }
    }
}
