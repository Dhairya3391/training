// Module: PortalService
// Purpose: applies contribution and review rules.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using BasicApi.DAL;
using BasicApi.Models.POCO;

namespace BasicApi.Services;

/// <summary>DB-backed portal data plus the period/quarter rules.</summary>
public sealed class PortalService(DALPortal dal)
{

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
    public List<ReviewPeriod> GetPeriods()
    {
        var current = FiscalPeriod(DateOnly.FromDateTime(DateTime.UtcNow));
        var previous = FiscalPeriod(current.StartDate.AddDays(-1));

        return
        [
            new ReviewPeriod(previous.Label, previous.StartDate, previous.EndDate, isLocked: true),
            current
        ];
    }

    /// <summary>Finds a review window by label, case-insensitive.</summary>
    public ReviewPeriod? FindPeriod(string label) =>
        GetPeriods().FirstOrDefault(period =>
            period.Label.Equals(label, StringComparison.OrdinalIgnoreCase));

    private static string QuarterFor(DateOnly workDate) => FiscalPeriod(workDate).Label;

    private static ReviewPeriod FiscalPeriod(DateOnly date)
    {
        var quarter = ((date.Month + 8) % 12) / 3 + 1;
        var fiscalYear = date.Month >= 4 ? date.Year + 1 : date.Year;
        var start = quarter switch
        {
            1 => new DateOnly(fiscalYear - 1, 4, 1),
            2 => new DateOnly(fiscalYear - 1, 7, 1),
            3 => new DateOnly(fiscalYear - 1, 10, 1),
            _ => new DateOnly(fiscalYear, 1, 1)
        };

        return new ReviewPeriod(
            $"Q{quarter} FY{fiscalYear % 100:00}",
            start,
            start.AddMonths(3).AddDays(-1),
            isLocked: false);
    }
}
