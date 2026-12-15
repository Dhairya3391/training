// Module: TokenService
// Purpose: validates demo credentials and issues JWTs.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.Security.Claims;
using System.Text;
using BasicApi.Helpers;
using BasicApi.Models.DTO;
using BasicApi.Models.POCO;
using BasicApi.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BasicApi.Services;

public sealed class TokenService(IOptions<JwtOptions> options, PortalService portal)
{
    public async Task<LoginResponse?> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await portal.FindUserAsync(username, cancellationToken);
        if (user is null || !PasswordHash.Verify(user.Username, user.PasswordHash, password))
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
