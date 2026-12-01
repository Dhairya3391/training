// Module: Services / ReviewService
// Purpose: 360-feedback path with chart-derived direction.
// Description: Direction is never trusted from input: above-you is
//   Downward, below-you is Upward, otherwise Peer. Chain-walk in
//   IsManagerOf handles multi-level lines (sneha under ajay under hardd).
//   Self-review and 1-5 range are rejected up front as Result.Fail.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Feedback facade. Overall tasks: create/list/update/delete reviews safely.
/// </summary>
public interface IReviewService
{
    /// <summary>
    /// Tasks: validate + stamp direction + insert.
    /// Called From: PortalFlow.UpwardReview.
    /// </summary>
    /// <param name="request">Data type CreateReviewRequest. Example: sneha -&gt; ajay, 5 stars, period 1.</param>
    /// <returns>Ok(row with derived Direction) or Fail(reason).</returns>
    Result<PortalReview> CreateReview(CreateReviewRequest request);

    /// <summary>
    /// Tasks: reviews received by one person in a quarter.
    /// </summary>
    /// <param name="employeeId">Data type int. Example: ajay's id.</param>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <returns>Ok(list, possibly empty).</returns>
    Result<List<PortalReview>> GetReviewsForEmployee(int employeeId, int periodId);

    /// <summary>
    /// Tasks: overwrite rating + comment on one review.
    /// </summary>
    /// <param name="id">Data type int.</param>
    /// <param name="newRating">Data type int, 1-5. Example: 5.</param>
    /// <param name="newComment">Data type string?, null clears. Example: "great quarter".</param>
    /// <returns>Ok(updated) or Fail(reason).</returns>
    Result<PortalReview> UpdateReview(int id, int newRating, string? newComment);

    /// <summary>
    /// Tasks: delete one review.
    /// </summary>
    /// <param name="id">Data type int.</param>
    /// <returns>Ok() or Fail("review not found").</returns>
    Result DeleteReview(int id);
}

/// <summary>
/// Default implementation. Overall tasks: guards, direction math, persistence.
/// </summary>
public class ReviewService : IReviewService
{
    #region Private Members

    /// <summary>Employees for chart walks + reviews for persistence.</summary>
    private readonly PortalContext _ctx;

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: capture the context.
    /// Called From: PortalFlow.Run setup.
    /// </summary>
    /// <param name="ctx">Data type PortalContext.</param>
    public ReviewService(PortalContext ctx)
    {
        _ctx = ctx;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: insert a review with server-derived direction.
    /// Called From: PortalFlow.UpwardReview step.
    /// Process logic: 1) rating 1-5 + no self-review; 2) both people must
    /// exist; 3) ResolveDirection via chart; 4) insert, mapping lock to Fail.
    /// Example: sneha -&gt; ajay stamps "Upward".
    /// </summary>
    /// <param name="request">Data type CreateReviewRequest.</param>
    /// <returns>Ok(row) or Fail(reason).</returns>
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

    /// <summary>
    /// Tasks: filter one quarter's reviews down to one ratee.
    /// </summary>
    /// <param name="employeeId">Data type int.</param>
    /// <param name="periodId">Data type int.</param>
    /// <returns>Ok(matching rows).</returns>
    public Result<List<PortalReview>> GetReviewsForEmployee(int employeeId, int periodId)
    {
        var all = _ctx.GetReviewsByPeriod(periodId);
        var mine = all.Where(r => r.ToEmployeeId == employeeId).ToList();
        return Result<List<PortalReview>>.Ok(mine);
    }

    /// <summary>
    /// Tasks: replace rating + comment after re-validating range.
    /// </summary>
    /// <param name="id">Data type int.</param>
    /// <param name="newRating">Data type int, 1-5.</param>
    /// <param name="newComment">Data type string?, replacement text.</param>
    /// <returns>Ok(updated) or Fail(reason).</returns>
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

    /// <summary>
    /// Tasks: remove one review after existence check.
    /// </summary>
    /// <param name="id">Data type int.</param>
    /// <returns>Ok() or Fail("review not found").</returns>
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

    /// <summary>
    /// Tasks: map a pair to Upward/Downward/Peer.
    /// Called From: CreateReview only.
    /// Process logic: manager-of either way decides; same branch level
    /// or cross-branch falls to Peer. Example: sneha/ajay = Upward.
    /// </summary>
    /// <param name="fromId">Data type int, rater.</param>
    /// <param name="toId">Data type int, ratee.</param>
    /// <returns>One of "Downward", "Upward", "Peer".</returns>
    private string ResolveDirection(int fromId, int toId)
    {
        // Above you is Downward, below you is Upward, same level is Peer.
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

    /// <summary>
    /// Tasks: true when managerId sits anywhere above employeeId.
    /// Called From: ResolveDirection (both directions).
    /// Process logic: climb ManagerId chain; false on broken links too
    /// (safer than throwing mid-review). Example: ajay over sneha = true.
    /// </summary>
    /// <param name="managerId">Data type int, alleged boss.</param>
    /// <param name="employeeId">Data type int, alleged report.</param>
    /// <returns>True when the chain passes through managerId.</returns>
    private bool IsManagerOf(int managerId, int employeeId)
    {
        var emp = _ctx.GetEmployee(employeeId);
        if (emp == null)
        {
            return false;
        }
        int? cur = emp.ManagerId;
        // Purpose of loop: walk up until top (null) or a match.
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
