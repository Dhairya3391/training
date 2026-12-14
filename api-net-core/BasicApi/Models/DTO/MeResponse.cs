// Module: current-user model
// Purpose: Current-user projection returned by GET /api/v1/auth/me.
// Description: Reads the sub, displayName and role claims.
// Original Author: dhairya

namespace BasicApi.Models.DTO;

public sealed class MeResponse
{
    public MeResponse(string username, string displayName, string role)
    {
        Username = username;
        DisplayName = displayName;
        Role = role;
    }

    public string Username { get; init; }
    public string DisplayName { get; init; }
    public string Role { get; init; }
}
