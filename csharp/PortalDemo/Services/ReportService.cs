// Module: Services / ReportService
// Purpose: Read-only aggregates (appraisal report + team grid).
// Description: Sums effort and ratings in separate passes, then joins in
//   memory. Why separate: joining contributions to reviews in one SQL row
//   set would fan out (2 contribs x 3 reviews = 6 rows) and inflate
//   SUM(effort). So: dict of effort, two dicts of rating sum/count, then
//   one row per employee. Example: ajay 4.5h over 2 reviews = avg 4.5.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Reporting facade. Overall tasks: build appraisal + grid rows as Results.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Tasks: one row per employee for the quarter.
    /// Called From: PortalFlow.Report.
    /// </summary>
    /// <param name="periodId">Data type int. Example: 1 (Q1 FY27).</param>
    /// <returns>Ok(rows) or Fail("quarter not found").</returns>
    Result<List<AppraisalReportRecord>> GetAppraisalReport(int periodId);

    /// <summary>
    /// Tasks: contributions of a manager's direct reports, date-ordered.
    /// Called From: PortalFlow.TeamGrid.
    /// </summary>
    /// <param name="managerId">Data type int. Example: ajay's id.</param>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <returns>Ok(rows) or Fail("manager not found").</returns>
    Result<List<TeamGridRow>> GetTeamGrid(int managerId, int periodId);
}

/// <summary>
/// In-memory aggregator over PortalContext. Overall tasks: effort math,
//   rating math, name resolution, ordering.
/// </summary>
public class ReportService : IReportService
{
    #region Private Members

    /// <summary>Read source for periods, employees, contributions, reviews.</summary>
    private readonly PortalContext _ctx;

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: capture the context.
    /// Called From: PortalFlow.Run setup.
    /// </summary>
    /// <param name="ctx">Data type PortalContext.</param>
    public ReportService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: per-developer effort + avg rating for a quarter.
    /// Called From: PortalFlow.Report step.
    /// Process logic: 1) 404 when period missing; 2) sum effort by dev;
    /// 3) sum/count ratings by ratee; 4) emit one record per employee
    /// (0 / 0.0 / 0 when they have nothing). Rounding to 2 dp.
    /// Example: Q1 = [ajay 4.5h avg 4.5 x2, khushi 3.0h ...].
    /// </summary>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <returns>Ok(list) or Fail("quarter not found").</returns>
    public Result<List<AppraisalReportRecord>> GetAppraisalReport(int periodId)
    {
        var period = _ctx.GetPeriod(periodId);
        if (period == null)
        {
            return Result<List<AppraisalReportRecord>>.Fail("quarter not found");
        }

        // Pass 1: effort. Purpose of loop: collapse N contribution rows
        // per dev into one total (dict add-or-accumulate).
        var effortByDev = new Dictionary<int, decimal>();
        foreach (var c in _ctx.GetContributionsByPeriod(periodId))
        {
            if (effortByDev.ContainsKey(c.DeveloperId))
            {
                effortByDev[c.DeveloperId] = effortByDev[c.DeveloperId] + c.Effort;
            }
            else
            {
                effortByDev.Add(c.DeveloperId, c.Effort);
            }
        }

        // Pass 2: ratings. Kept apart from effort on purpose (see file
        // header on fan-out). sum + count per ratee.
        var sumByDev = new Dictionary<int, double>();
        var countByDev = new Dictionary<int, int>();
        foreach (var r in _ctx.GetReviewsByPeriod(periodId))
        {
            if (sumByDev.ContainsKey(r.ToEmployeeId))
            {
                sumByDev[r.ToEmployeeId] = sumByDev[r.ToEmployeeId] + r.Rating;
                countByDev[r.ToEmployeeId] = countByDev[r.ToEmployeeId] + 1;
            }
            else
            {
                sumByDev.Add(r.ToEmployeeId, r.Rating);
                countByDev.Add(r.ToEmployeeId, 1);
            }
        }

        var employees = _ctx.GetEmployees()
            .OrderBy(e => e.Name)
            .ToList();

        // Pass 3: join. Purpose of loop: one output row per employee even
        // when they have no effort/reviews (left-join behaviour).
        var rows = new List<AppraisalReportRecord>();
        foreach (var e in employees)
        {
            decimal effort = effortByDev.ContainsKey(e.Id) ? effortByDev[e.Id] : 0;
            double avg = 0;
            int count = 0;
            if (countByDev.ContainsKey(e.Id))
            {
                count = countByDev[e.Id];
                avg = Math.Round(sumByDev[e.Id] / count, 2);
            }
            rows.Add(new AppraisalReportRecord(e.Name, effort, avg, count));
        }

        return Result<List<AppraisalReportRecord>>.Ok(rows);
    }

    /// <summary>
    /// Tasks: direct-report contributions for a manager + quarter.
    /// Called From: PortalFlow.TeamGrid step.
    /// Process logic: 1) 404 when manager missing; 2) id-set of reports;
    /// 3) filter period rows to that set, order by date; 4) resolve names
    /// ("unknown" fallback keeps the grid alive on stale FKs).
    /// </summary>
    /// <param name="managerId">Data type int. Example: ajay's id.</param>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <returns>Ok(rows) or Fail("manager not found").</returns>
    public Result<List<TeamGridRow>> GetTeamGrid(int managerId, int periodId)
    {
        var manager = _ctx.GetEmployee(managerId);
        if (manager == null)
        {
            return Result<List<TeamGridRow>>.Fail("manager not found");
        }

        var team = _ctx.GetEmployees()
            .Where(e => e.ManagerId == managerId)
            .Select(e => e.Id)
            .ToHashSet();

        var contributions = _ctx.GetContributionsByPeriod(periodId)
            .Where(c => team.Contains(c.DeveloperId))
            .OrderBy(c => c.WorkDate)
            .ToList();

        var rows = new List<TeamGridRow>();
        // Purpose of loop: attach a printable name to each contribution.
        foreach (var c in contributions)
        {
            var dev = _ctx.GetEmployee(c.DeveloperId);
            rows.Add(new TeamGridRow
            {
                DeveloperName = dev?.Name ?? "unknown",
                WorkType = c.WorkType,
                Effort = c.Effort,
                WorkDate = c.WorkDate
            });
        }

        return Result<List<TeamGridRow>>.Ok(rows);
    }

    #endregion
}
