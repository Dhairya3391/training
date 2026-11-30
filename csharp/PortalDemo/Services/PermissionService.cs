// Permission service. Checks if a role holds a permission code.
// The grants table mirrors appRolePermission in MySQL.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public interface IPermissionService
{
    bool HasPermission(string role, string permission);
    void LockPeriod(int periodId, string actingRole);
}

public class PermissionService : IPermissionService
{
    #region Private Members

    private readonly PortalContext _ctx;

    // Mirrors appRolePermission. Granting is editing this, not the code.
    private static readonly Dictionary<string, HashSet<string>> Grants = BuildGrants();

    private static Dictionary<string, HashSet<string>> BuildGrants()
    {
        var grants = new Dictionary<string, HashSet<string>>();

        var jr = new HashSet<string>
        {
            "contribution.create", "review.give", "review.view.own"
        };
        grants.Add("JrDeveloper", jr);

        var sr = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team"
        };
        grants.Add("SrDeveloper", sr);

        var tl = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team"
        };
        grants.Add("TeamLead", tl);

        var apl = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team", "review.view.all"
        };
        grants.Add("AssistantProjectLead", apl);

        var pl = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team", "review.view.all", "period.lock", "user.manage"
        };
        grants.Add("ProjectLead", pl);

        var arch = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team", "review.view.all"
        };
        grants.Add("ProjectArchitect", arch);

        return grants;
    }

    #endregion

    #region Constructors

    public PermissionService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

    public bool HasPermission(string role, string permission)
    {
        if (Grants.ContainsKey(role) == false)
        {
            return false;
        }
        return Grants[role].Contains(permission);
    }

    public void LockPeriod(int periodId, string actingRole)
    {
        if (HasPermission(actingRole, "period.lock") == false)
        {
            throw new PermissionDeniedException(actingRole, "lock a period");
        }
        var p = _ctx.GetPeriod(periodId);
        if (p == null)
        {
            throw new EntityNotFoundException("quarter", periodId);
        }
        p.IsLocked = true;
        _ctx.UpdatePeriod(p);
    }

    #endregion
}
