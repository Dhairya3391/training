using System.Security.Claims;
using System.Text;
using BasicApi.Models;
using BasicApi.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BasicApi.Services;

public sealed class TokenService(IOptions<JwtOptions> options, PortalService portal)
{
    public LoginResponse? Login(string username, string password)
    {
        var user = portal.FindUser(username);
        if (user is null || user.Password != password)
        {
            return null;
        }

        var jwt = options.Value;
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", user.Username),
                new Claim("displayName", user.DisplayName),
                new Claim("role", user.Role.ToString())
            ]),
            Expires = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                SecurityAlgorithms.HmacSha256)
        });

        return new LoginResponse(token, jwt.ExpiryMinutes, user.Role.ToString(), user.DisplayName);
    }
}
