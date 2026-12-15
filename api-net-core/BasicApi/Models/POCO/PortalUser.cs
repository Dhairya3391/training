// Module: PortalUser
// Purpose: represents a user record used for authentication.
// Description: part of the appraisal portal API.
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public sealed class PortalUser
{
    public PortalUser(int id, string username, string passwordHash, string displayName, EmployeeRole role)
    {
        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        DisplayName = displayName;
        Role = role;
    }

    public int Id { get; init; }
    public string Username { get; init; }
    public string PasswordHash { get; init; }
    public string DisplayName { get; init; }
    public EmployeeRole Role { get; init; }
}
