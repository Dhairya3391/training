// Module: authorization policy names
// Purpose: Names of the authorization policies used by [Authorize] and RequireAuthorization.
// Description: Single source of truth so routes and controllers cannot drift.
// Original Author: dhairya

namespace BasicApi.Settings;

public static class Policies
{
    public const string Leads = "Leads";
}
