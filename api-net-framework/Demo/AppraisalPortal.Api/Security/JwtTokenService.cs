using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// JWT issue for the portal demo. On .NET Framework this is the classic
    /// JwtSecurityTokenHandler; the Core module uses the modern JsonWebTokenHandler.
    /// Validation is owned by the OWIN JWT middleware in Startup.cs.
    /// </summary>
    public class JwtTokenService
    {
        public const string Issuer = "AppraisalPortal";
        public const string Audience = "AppraisalPortal.Client";
        public const string Secret = "appraisal-portal-dev-signing-secret-0123456789abcdef";
        public const string RoleClaimType = "role";

        public string CreateToken(string username, string displayName, string role,
            int employeeId, int hours = 2)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = Issuer,
                Audience = Audience,
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("sub", username),
                    new Claim("employeeId", employeeId.ToString()),
                    new Claim("displayName", displayName),
                    new Claim(RoleClaimType, role)
                }),
                NotBefore = DateTime.UtcNow.AddMinutes(-5),
                Expires = DateTime.UtcNow.AddMinutes(60 * hours),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)),
                    SecurityAlgorithms.HmacSha256)
            });

            return handler.WriteToken(token);
        }
    }
}
