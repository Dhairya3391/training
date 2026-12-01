// Module: Services / ContributionService
// Purpose: Guard + create/update/delete path for logged work.
// Description: Validates first (ids, work type, positive effort), resolves
//   the quarter from WorkDate rather than trusting caller PeriodId, then
//   delegates to PortalContext which enforces the lock. I return Result
//   so the flow can print Fail messages instead of catching everywhere.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Work-logging facade. Overall tasks: validate, resolve quarter, persist.
/// </summary>
public interface IContributionService
{
    /// <summary>
    /// Tasks: validate + insert one contribution.
    /// Called From: PortalFlow LogWork / LockGuard / Leftovers.
    /// </summary>
    /// <param name="request">Data type CreateContributionRequest. Example: sneha + 3.0h Development on 2026-06-25.</param>
    /// <returns>Ok(row) or Fail(reason).</returns>
    Result<PortalContribution> CreateContribution(CreateContributionRequest request);

    /// <summary>
    /// Tasks: paged team contributions for a manager + quarter.
    /// </summary>
    /// <param name="managerId">Data type int. Example: ajay's id.</param>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <param name="page">Data type int, 1-based. Example: 1.</param>
    /// <param name="pageSize">Data type int. Example: 10.</param>
    /// <returns>Ok(page slice).</returns>
    Result<List<PortalContribution>> GetTeamContributions(int managerId, int periodId, int page, int pageSize);

    /// <summary>
    /// Tasks: change effort on one row.
    /// </summary>
    /// <param name="id">Data type int. Example: 7.</param>
    /// <param name="newEffort">Data type decimal, must be &gt; 0. Example: 1.5m.</param>
    /// <returns>Ok(updated) or Fail(reason).</returns>
    Result<PortalContribution> UpdateContribution(int id, decimal newEffort);

    /// <summary>
    /// Tasks: delete one row.
    /// </summary>
    /// <param name="id">Data type int. Example: 7.</param>
    /// <returns>Ok() or Fail("contribution not found").</returns>
    Result DeleteContribution(int id);
}

/// <summary>
/// Default implementation over PortalContext. Overall tasks: input guards,
//   quarter lookup, lock translation (exception to Fail).
/// </summary>
public class ContributionService : IContributionService
{
    #region Private Members

    /// <summary>Storage + lock enforcement behind this service.</summary>
    private readonly PortalContext _ctx;

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: capture the context.
    /// Called From: PortalFlow.Run setup.
    /// </summary>
    /// <param name="ctx">Data type PortalContext.</param>
    public ContributionService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: insert after validation + quarter resolution.
    /// Called From: LogWork (happy path), LockGuard (locked-quarter proof).
    /// Process logic: 1) reject bad developerId/workType/effort;
    /// 2) unknown developer = Fail; 3) find quarter covering WorkDate
    /// (caller never picks PeriodId, avoids cross-quarter lies);
    /// 4) insert, mapping QuarterLockedException to Fail.
    /// Example: 2026-06-25 resolves to Q1 FY27.
    /// </summary>
    /// <param name="request">Data type CreateContributionRequest. See interface.</param>
    /// <returns>Ok(inserted with Id + PeriodId) or Fail(reason).</returns>
    public Result<PortalContribution> CreateContribution(CreateContributionRequest request)
    {
        // Validate input before touching the database.
        if (request.DeveloperId <= 0)
        {
            return Result<PortalContribution>.Fail("developer id is required");
        }
        if (string.IsNullOrEmpty(request.WorkType))
        {
            return Result<PortalContribution>.Fail("work type is required");
        }
        if (request.Effort <= 0)
        {
            return Result<PortalContribution>.Fail("effort must be positive");
        }

        var employee = _ctx.GetEmployee(request.DeveloperId);
        if (employee == null)
        {
            return Result<PortalContribution>.Fail("developer not found");
        }

        // The quarter comes from the work date, not from the user.
        var period = FindPeriodForDate(request.WorkDate);
        if (period == null)
        {
            return Result<PortalContribution>.Fail("no quarter covers " + request.WorkDate.ToString("yyyy-MM-dd"));
        }

        try
        {
            var c = new PortalContribution
            {
                DeveloperId = request.DeveloperId,
                WorkType = request.WorkType,
                Effort = request.Effort,
                WorkDate = request.WorkDate,
                EvidenceLink = request.EvidenceLink,
                PeriodId = period.Id
            };
            _ctx.InsertContribution(c);
            return Result<PortalContribution>.Ok(c);
        }
        catch (QuarterLockedException ex)
        {
            return Result<PortalContribution>.Fail(ex.Message);
        }
    }

    /// <summary>
    /// Tasks: direct-report slice for a manager + quarter.
    /// Called From: grids needing paging (not the main flow today).
    /// Process logic: all period rows, keep those whose developer reports
    /// to managerId, then Skip/Take. page is 1-based.
    /// </summary>
    /// <param name="managerId">Data type int. Example: ajay's id.</param>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <param name="page">Data type int, 1-based. Example: 1.</param>
    /// <param name="pageSize">Data type int. Example: 10.</param>
    /// <returns>Ok(slice, possibly empty).</returns>
    public Result<List<PortalContribution>> GetTeamContributions(int managerId, int periodId, int page, int pageSize)
    {
        var all = _ctx.GetContributionsByPeriod(periodId);
        var team = _ctx.GetEmployees()
            .Where(e => e.ManagerId == managerId)
            .Select(e => e.Id)
            .ToHashSet();

        var filtered = all.Where(c => team.Contains(c.DeveloperId)).ToList();
        var paged = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Result<List<PortalContribution>>.Ok(paged);
    }

    /// <summary>
    /// Tasks: overwrite effort on one row.
    /// Called From: PortalFlow.Leftovers CRUD recap.
    /// </summary>
    /// <param name="id">Data type int.</param>
    /// <param name="newEffort">Data type decimal, must be &gt; 0. Example: 1.5m.</param>
    /// <returns>Ok(updated) or Fail("contribution not found" / "effort must be positive").</returns>
    public Result<PortalContribution> UpdateContribution(int id, decimal newEffort)
    {
        var c = _ctx.GetContribution(id);
        if (c == null)
        {
            return Result<PortalContribution>.Fail("contribution not found");
        }
        if (newEffort <= 0)
        {
            return Result<PortalContribution>.Fail("effort must be positive");
        }
        c.Effort = newEffort;
        _ctx.UpdateContribution(c);
        return Result<PortalContribution>.Ok(c);
    }

    /// <summary>
    /// Tasks: remove one row after existence check.
    /// </summary>
    /// <param name="id">Data type int.</param>
    /// <returns>Ok() or Fail("contribution not found").</returns>
    public Result DeleteContribution(int id)
    {
        var c = _ctx.GetContribution(id);
        if (c == null)
        {
            return Result.Fail("contribution not found");
        }
        _ctx.DeleteContribution(id);
        return Result.Ok();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Tasks: find the quarter whose window covers a date.
    /// Called From: CreateContribution only.
    /// Process logic: linear scan of periods; first inclusive match wins.
    /// Fine for a handful of quarters, would want an indexed query at scale.
    /// Example: 2026-06-25 hits Q1 FY27 (04-01..06-30).
    /// </summary>
    /// <param name="date">Data type DateTime. Example: 2026-06-25.</param>
    /// <returns>The period, or null when no window covers it.</returns>
    private PortalPeriod? FindPeriodForDate(DateTime date)
    {
        // Purpose of loop: date-in-window search across few quarters.
        foreach (var p in _ctx.GetPeriods())
        {
            if (date.Date >= p.StartDate.Date && date.Date <= p.EndDate.Date)
            {
                return p;
            }
        }
        return null;
    }

    #endregion
}
