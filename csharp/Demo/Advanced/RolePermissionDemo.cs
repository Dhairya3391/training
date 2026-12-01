// Module: role permissions demo
// Purpose: answer "may this role do that" before sensitive actions run
// Description: in-memory mirror of the permission tables for offline runs.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// The API's gatekeeper question — "may this role do that" — answered from
/// memory here. Each HashSet mirrors the appRolePermission table, so the
/// check reads the same once the DB is wired in.
/// </summary>
public static class RolePermissionDemo
{
    #region Private Members

    // Grants per role. Key: role name, e.g. 'TeamLead'. Value: HashSet of
    // permission codes, e.g. 'period.lock'. Unknown roles hold nothing.
    // I kept this in-memory so the demo runs without MySQL.
    private static readonly Dictionary<string, HashSet<string>> Grants = new()
    {
        ["JrDeveloper"] = ["contribution.create", "review.give", "review.view.own"],
        ["SrDeveloper"] = ["contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team"],
        ["TeamLead"] = ["contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team"],
        ["ProjectLead"] = ["contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team", "review.view.all", "period.lock", "user.manage"],
    };

    #endregion

    #region Public Methods

    /// <summary>
    /// Membership test against Grants. Called from Run. Process: look up
    /// the role, check the set contains the code. Unknown role is false.
    /// </summary>
    /// <param name="role">string role name. Possible values: 'JrDeveloper',
    /// 'SrDeveloper', 'TeamLead', 'ProjectLead', e.g. 'TeamLead'.</param>
    /// <param name="permission">string dotted code. Possible values:
    /// 'period.lock', 'review.view.all', 'user.manage', etc.,
    /// e.g. 'period.lock'.</param>
    /// <returns>bool true when the role holds the permission.</returns>
    public static bool HasPermission(string role, string permission) =>
        Grants.TryGetValue(role, out var held) && held.Contains(permission);

    /// <summary>
    /// Asks period.lock for two roles. Called from Program.cs, once at
    /// startup. Process: HasPermission for TeamLead (expect false) and
    /// ProjectLead (expect true), print both.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Role Permissions");

        Console.WriteLine($"TeamLead may lock a period: {HasPermission("TeamLead", "period.lock")}");
        Console.WriteLine($"ProjectLead may lock a period: {HasPermission("ProjectLead", "period.lock")}");

        Console.WriteLine();
    }

    #endregion
}
