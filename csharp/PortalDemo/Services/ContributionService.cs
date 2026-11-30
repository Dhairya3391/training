// Business logic layer. Services orchestrate repositories, enforce
// rules, and return Result<T> instead of throwing for expected failures.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

using System.Security.Cryptography;
using System.Text;

public interface IContributionService
{
    Result<PortalContribution> CreateContribution(CreateContributionRequest request);
    Result<List<PortalContribution>> GetTeamContributions(int managerId, int periodId, int page, int pageSize);
    Result<PortalContribution> UpdateContribution(int id, decimal newEffort);
    Result DeleteContribution(int id);
}

public class ContributionService : IContributionService
{
    #region Private Members

    private readonly PortalContext _ctx;

    #endregion

    #region Constructors

    public ContributionService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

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

    private PortalPeriod? FindPeriodForDate(DateTime date)
    {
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
