// Module: portal user model
// Purpose: An in-memory portal user used by the demo login.
// Description: Plain class, matching the model rule: no records in this project.
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public sealed class PortalUser
{
    public PortalUser(int id, string username, string password, string displayName, EmployeeRole role)
    {
        Id = id;
        Username = username;
        Password = password;
        DisplayName = displayName;
        Role = role;
    }

    public int Id { get; init; }
    public string Username { get; init; }
    public string Password { get; init; }
    public string DisplayName { get; init; }
    public EmployeeRole Role { get; init; }
}
