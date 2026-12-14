// Module: app info model
// Purpose: App/environment facts returned by the conventional home route.
// Description: Shows the OpenAPI and Scalar URLs and the login hint.
// Original Author: dhairya

namespace BasicApi.Models.DTO;

public sealed class AppInfo
{
    public AppInfo(string name, string environment, string openApi, string scalar, string login)
    {
        Name = name;
        Environment = environment;
        OpenApi = openApi;
        Scalar = scalar;
        Login = login;
    }

    public string Name { get; init; }
    public string Environment { get; init; }
    public string OpenApi { get; init; }
    public string Scalar { get; init; }
    public string Login { get; init; }
}
