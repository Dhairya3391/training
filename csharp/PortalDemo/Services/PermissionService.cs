// Module: Services / PermissionService
// Purpose: Answer "may role X do Y?" and enforce the lock-quarter rule.
// Description: Grants live in a static dictionary mirroring the
//   appRolePermission table in MySQL, so granting is a data edit, not a
//   code change. Only ProjectLead holds period.lock + user.manage; every
//   role keeps contribution.create + review.give. LockPeriod throws
//   PermissionDeniedException rather than returning Result, since the
//   flow wants try/catch for the denied-then-allowed demo.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Permission gate. Overall tasks: check grants and freeze quarters.
/// </summary>
public interface IPermissionService
{
    /// <summary>
    /// Tasks: true when role holds the code.
    /// </summary>
    /// <param name="role">Data type string. Possible values: JrDeveloper, SrDeveloper, TeamLead, AssistantProjectLead, ProjectLead, ProjectArchitect. Example: "TeamLead".</param>
    /// <param name="permission">Data type string. Possible values: contribution.create, contribution.view.team, review.give, review.view.own, review.view.team, review.view.all, period.lock, user.manage. Example: "period.lock".</param>
    /// <returns>True when granted. Example: false for TeamLead + period.lock.</returns>
    bool HasPermission(string role, string permission);

    /// <summary>
    /// Tasks: freeze a quarter when allowed, else throw.
    /// Called From: PortalFlow.Lock step.
    /// </summary>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <param name="actingRole">Data type string. Example: "ProjectLead".</param>
    void LockPeriod(int periodId, string actingRole);
}

/// <summary>
/// Dictionary-backed gate. Overall tasks: hold Grants, check, lock.
/// </summary>
public class PermissionService : IPermissionService
{
    #region Private Members

    /// <summary>Shared DB handle for period lookup/update. Example: PortalContext over OrmLite.</summary>
    private readonly PortalContext _ctx;

    /// <summary>
    /// Role to permission codes. Possible values per role: see BuildGrants
    /// sets below. Example: Grants["ProjectLead"] contains "period.lock".
    /// I keep it static readonly so every instance shares one copy.
    /// </summary>
    private static readonly Dictionary<string, HashSet<string>> Grants = BuildGrants();

    /// <summary>
    /// Tasks: build the role map once.
    /// Called From: static Grants initializer, exactly once.
    /// Process logic: hand-list each role's codes; adding a grant here is
    /// the demo equivalent of INSERT into appRolePermission.
    /// </summary>
    /// <returns>Role to code-set map.</returns>
    private static Dictionary<string, HashSet<string>> BuildGrants()
    {
        var grants = new Dictionary<string, HashSet<string>>();

        // Junior: log own work + give/view own reviews only.
        var jr = new HashSet<string>
        {
            "contribution.create", "review.give", "review.view.own"
        };
        grants.Add("JrDeveloper", jr);

        // Senior: plus team views.
        var sr = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team"
        };
        grants.Add("SrDeveloper", sr);

        // TL deliberately same as Sr: no lock grant, so the flow can
        // demo a denied lock before the PL succeeds.
        var tl = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team"
        };
        grants.Add("TeamLead", tl);

        // APL: sees everything, still cannot lock.
        var apl = new HashSet<string>
        {
            "contribution.create", "contribution.view.team", "review.give", "review.view.own", "review.view.team", "review.view.all"
        };
        grants.Add("AssistantProjectLead", apl);

        // PL: the only locker + user manager.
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

    /// <summary>
    /// Tasks: capture the context for period reads/writes.
    /// Called From: PortalFlow.Run setup.
    /// </summary>
    /// <param name="ctx">Data type PortalContext. Example: new PortalContext(factory).</param>
    public PermissionService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: check the Grants map.
    /// Called From: LockPeriod guard + any caller pre-check.
    /// Process logic: unknown role = false (deny by default, safer).
    /// </summary>
    /// <param name="role">Data type string. Example: "TeamLead".</param>
    /// <param name="permission">Data type string. Example: "period.lock".</param>
    /// <returns>True when the set contains it.</returns>
    public bool HasPermission(string role, string permission)
    {
        if (Grants.ContainsKey(role) == false)
        {
            return false;
        }
        return Grants[role].Contains(permission);
    }

    /// <summary>
    /// Tasks: freeze a quarter (two-step: gate then flip).
    /// Called From: PortalFlow.Lock.
    /// Process logic: 1) deny without period.lock; 2) 404 when period
    /// missing; 3) set IsLocked + update. Throws so the flow's catch can
    /// print the TeamLead-denied line.
    /// </summary>
    /// <param name="periodId">Data type int. Example: 1 (Q1 FY27).</param>
    /// <param name="actingRole">Data type string. Example: "ProjectLead".</param>
    /// <returns>Void; throws PermissionDeniedException or EntityNotFoundException on failure.</returns>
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
