// Module: role permissions demo
// Purpose: answer may this role do that before sensitive actions run
// Description: in-memory mirror of the permission tables for offline runs
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Runs the role-permission demo and prints the result.
/// Real-life use: the API asks "may this role do that" before
/// every sensitive action (lock a period, view all reviews).
/// The HashSet per role mirrors the appRolePermission table —
/// same data, checked in memory.
/// </summary>
public static class RolePermissionDemo
{
    #region Private Members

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
    /// Checks whether a role holds a permission code.
    /// Unknown roles hold nothing.
    /// </summary>
    public static bool HasPermission(string role, string permission) =>
        Grants.TryGetValue(role, out var held) && held.Contains(permission);

    /// <summary>
    /// Checks period.lock for two roles. Called once from
    /// Program.cs.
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
