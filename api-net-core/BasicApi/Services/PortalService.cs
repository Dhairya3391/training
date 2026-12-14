// Module: portal service
// Purpose: the rules shared by the minimal-API resources.
// Description: users, contributions and reviews come from MySQL through
//   DALPortal; review periods stay configuration because they are fixed
//   windows, not user data. Quarter is derived here, never sent by the client.
// Original Author: dhairya

using BasicApi.DAL;
using BasicApi.Models.POCO;

namespace BasicApi.Services;

/// <summary>DB-backed portal data plus the period/quarter rules.</summary>
public sealed class PortalService(DALPortal dal)
{
    #region Private Fields

    private static readonly List<ReviewPeriod> Periods =
    [
        new("Q4 FY26", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), isLocked: true),
        new("Q1 FY27", new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30), isLocked: false)
    ];

    #endregion

    #region Public Methods

    /// <summary>Finds a user by name for login and reviewee checks.</summary>
    public Task<PortalUser?> FindUserAsync(string username, CancellationToken cancellationToken = default) =>
        dal.FindUserAsync(username, cancellationToken);

    /// <summary>Lists contributions, optionally filtered by developer and quarter.</summary>
    public Task<List<Contribution>> GetContributionsAsync(
        string? developer,
        string? quarter,
        CancellationToken cancellationToken = default) =>
        dal.GetContributionsAsync(developer, quarter, cancellationToken);

    /// <summary>Finds one contribution by id.</summary>
    public Task<Contribution?> FindContributionAsync(int id, CancellationToken cancellationToken = default) =>
        dal.FindContributionAsync(id, cancellationToken);

    /// <summary>Inserts a contribution and returns the new row with its id and quarter.</summary>
    public async Task<Contribution> AddContributionAsync(
        string developer,
        ContributionType type,
        decimal effort,
        DateOnly workDate,
        string? evidenceLink,
        CancellationToken cancellationToken = default)
    {
        var objContribution = new Contribution(
            0,
            developer,
            type,
            effort,
            workDate,
            QuarterFor(workDate),
            evidenceLink);

        var id = await dal.InsertContributionAsync(objContribution, cancellationToken);
        return new Contribution(id, developer, type, effort, workDate, objContribution.Quarter, evidenceLink);
    }

    /// <summary>Deletes a contribution. False when the id does not exist.</summary>
    public Task<bool> DeleteContributionAsync(int id, CancellationToken cancellationToken = default) =>
        dal.DeleteContributionAsync(id, cancellationToken);

    /// <summary>Lists every review.</summary>
    public Task<List<Review>> GetReviewsAsync(CancellationToken cancellationToken = default) =>
        dal.GetReviewsAsync(cancellationToken);

    /// <summary>Inserts a review. The reviewer comes from the JWT, not the body.</summary>
    public async Task<Review> AddReviewAsync(
        string fromUser,
        string toUser,
        ReviewDirection direction,
        int rating,
        string? comment,
        string period,
        CancellationToken cancellationToken = default)
    {
        var objReview = new Review(0, fromUser, toUser, direction, rating, comment, period);
        var id = await dal.InsertReviewAsync(objReview, cancellationToken);
        return new Review(id, fromUser, toUser, direction, rating, comment, period);
    }

    /// <summary>Lists the review windows.</summary>
    public List<ReviewPeriod> GetPeriods() => Periods.ToList();

    /// <summary>Finds a review window by label, case-insensitive.</summary>
    public ReviewPeriod? FindPeriod(string label) =>
        Periods.FirstOrDefault(period =>
            period.Label.Equals(label, StringComparison.OrdinalIgnoreCase));

    #endregion

    #region Private Methods

    private static string QuarterFor(DateOnly workDate) =>
        Periods.FirstOrDefault(period => workDate >= period.StartDate && workDate <= period.EndDate)?.Label
        ?? "Unassigned";

    #endregion
}
