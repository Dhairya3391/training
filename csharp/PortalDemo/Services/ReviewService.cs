// Review service. Handles 360 feedback: direction is derived from the
// org chart, not typed by the user.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public interface IReviewService
{
    Result<PortalReview> CreateReview(CreateReviewRequest request);
    Result<List<PortalReview>> GetReviewsForEmployee(int employeeId, int periodId);
    Result<PortalReview> UpdateReview(int id, int newRating, string? newComment);
    Result DeleteReview(int id);
}

public class ReviewService : IReviewService
{
    #region Private Members

    private readonly PortalContext _ctx;

    #endregion

    #region Constructors

    public ReviewService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

    public Result<PortalReview> CreateReview(CreateReviewRequest request)
    {
        if (request.Rating < 1 || request.Rating > 5)
        {
            return Result<PortalReview>.Fail("rating must be 1-5");
        }
        if (request.FromEmployeeId == request.ToEmployeeId)
        {
            return Result<PortalReview>.Fail("cannot review yourself");
        }

        var from = _ctx.GetEmployee(request.FromEmployeeId);
        if (from == null)
        {
            return Result<PortalReview>.Fail("reviewer not found");
        }
        var to = _ctx.GetEmployee(request.ToEmployeeId);
        if (to == null)
        {
            return Result<PortalReview>.Fail("reviewee not found");
        }

        // Direction is worked out from the chart.
        string direction = ResolveDirection(request.FromEmployeeId, request.ToEmployeeId);

        try
        {
            var r = new PortalReview
            {
                FromEmployeeId = request.FromEmployeeId,
                ToEmployeeId = request.ToEmployeeId,
                Direction = direction,
                Comment = request.Comment,
                Rating = request.Rating,
                PeriodId = request.PeriodId
            };
            _ctx.InsertReview(r);
            return Result<PortalReview>.Ok(r);
        }
        catch (QuarterLockedException ex)
        {
            return Result<PortalReview>.Fail(ex.Message);
        }
    }

    public Result<List<PortalReview>> GetReviewsForEmployee(int employeeId, int periodId)
    {
        var all = _ctx.GetReviewsByPeriod(periodId);
        var mine = all.Where(r => r.ToEmployeeId == employeeId).ToList();
        return Result<List<PortalReview>>.Ok(mine);
    }

    public Result<PortalReview> UpdateReview(int id, int newRating, string? newComment)
    {
        if (newRating < 1 || newRating > 5)
        {
            return Result<PortalReview>.Fail("rating must be 1-5");
        }
        var r = _ctx.GetReview(id);
        if (r == null)
        {
            return Result<PortalReview>.Fail("review not found");
        }
        r.Rating = newRating;
        r.Comment = newComment;
        _ctx.UpdateReview(r);
        return Result<PortalReview>.Ok(r);
    }

    public Result DeleteReview(int id)
    {
        var r = _ctx.GetReview(id);
        if (r == null)
        {
            return Result.Fail("review not found");
        }
        _ctx.DeleteReview(id);
        return Result.Ok();
    }

    #endregion

    #region Private Methods

    // Above you is Downward, below you is Upward, same level is Peer.
    private string ResolveDirection(int fromId, int toId)
    {
        if (IsManagerOf(fromId, toId))
        {
            return "Downward";
        }
        if (IsManagerOf(toId, fromId))
        {
            return "Upward";
        }
        return "Peer";
    }

    private bool IsManagerOf(int managerId, int employeeId)
    {
        var emp = _ctx.GetEmployee(employeeId);
        if (emp == null)
        {
            return false;
        }
        int? cur = emp.ManagerId;
        while (cur.HasValue)
        {
            if (cur.Value == managerId)
            {
                return true;
            }
            var boss = _ctx.GetEmployee(cur.Value);
            if (boss == null)
            {
                return false;
            }
            cur = boss.ManagerId;
        }
        return false;
    }

    #endregion
}
