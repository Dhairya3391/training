// Module: login response model
// Purpose: Login result returned to the client: token, expiry, role, display name.
// Description: The token is a JWT signed with JwtOptions.Key.
// Original Author: dhairya

namespace BasicApi.Models.DTO;

public sealed class LoginResponse
{
    public LoginResponse(string token, int expiresInMinutes, string role, string displayName)
    {
        Token = token;
        ExpiresInMinutes = expiresInMinutes;
        Role = role;
        DisplayName = displayName;
    }

    public string Token { get; init; }
    public int ExpiresInMinutes { get; init; }
    public string Role { get; init; }
    public string DisplayName { get; init; }
}
