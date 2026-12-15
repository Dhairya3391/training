// Module: MeResponse
// Purpose: returns the authenticated user profile.
// Description: part of the appraisal portal API.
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
