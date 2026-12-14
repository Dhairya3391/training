// Module: rate limiter policy names
// Purpose: Names of the rate limiter policies applied to endpoints.
// Description: Matches the policy names registered in Program.cs.
// Original Author: dhairya

namespace BasicApi.Settings;

public static class RateLimits
{
    public const string Writes = "writes";
    public const string Login = "login";
}
