// Module: LoginResponse
// Purpose: returns a JWT and basic account details.
// Description: part of the appraisal portal API.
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
