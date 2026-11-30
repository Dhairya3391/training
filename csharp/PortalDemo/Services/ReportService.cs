// Report service. Builds the appraisal report by summing effort and
// ratings separately, then joining. Joining both at once would multiply
// rows and inflate SUM(effort).
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public interface IReportService
{
    Result<List<AppraisalReportRecord>> GetAppraisalReport(int periodId);
    Result<List<TeamGridRow>> GetTeamGrid(int managerId, int periodId);
}

public class ReportService : IReportService
{
    #region Private Members

    private readonly PortalContext _ctx;

    #endregion

    #region Constructors

    public ReportService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

    public Result<List<AppraisalReportRecord>> GetAppraisalReport(int periodId)
    {
        var period = _ctx.GetPeriod(periodId);
        if (period == null)
        {
            return Result<List<AppraisalReportRecord>>.Fail("quarter not found");
        }

        // Sum effort per developer.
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

        // Sum ratings per developer.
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
