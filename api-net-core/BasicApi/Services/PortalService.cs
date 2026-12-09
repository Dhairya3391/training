using BasicApi.Models;

namespace BasicApi.Services;

/// <summary>In-memory portal data and business operations. Singleton: data survives requests.</summary>
public sealed class PortalService
{
    private readonly object _gate = new();

    private readonly List<PortalUser> _users =
    [
        new(1, "jr", "pass123", "Ajay", EmployeeRole.JuniorDeveloper),
        new(2, "sr", "pass123", "Sara", EmployeeRole.SeniorDeveloper),
        new(3, "tl", "pass123", "Tanvi", EmployeeRole.TeamLead),
        new(4, "pl", "pass123", "Priya", EmployeeRole.ProjectLead)
    ];

    private readonly List<ReviewPeriod> _periods =
    [
        new("Q4 FY26", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), IsLocked: true),
        new("Q1 FY27", new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30), IsLocked: false)
    ];

    private readonly List<Contribution> _contributions =
    [
        new(1, "ajay", ContributionType.Development, 2.5m, new DateOnly(2026, 5, 12), "Q1 FY27", "https://example.com/evidence/1"),
        new(2, "ajay", ContributionType.CodeReview, 1.0m, new DateOnly(2026, 6, 3), "Q1 FY27", "https://example.com/evidence/2")
    ];

    private readonly List<Review> _reviews =
    [
        new(1, "jr", "sr", ReviewDirection.Upward, 4, "Sara helped me a lot with joins.", "Q1 FY27")
    ];

    private int _nextContributionId = 2;
    private int _nextReviewId = 1;

    public PortalUser? FindUser(string username)
    {
        lock (_gate)
        {
            return _users.FirstOrDefault(user =>
                user.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }

    public List<Contribution> GetContributions(string? developer, string? quarter)
    {
        lock (_gate)
        {
            return _contributions
                .Where(item => developer is null || item.Developer.Equals(developer, StringComparison.OrdinalIgnoreCase))
                .Where(item => quarter is null || item.Quarter.Equals(quarter, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    public Contribution? FindContribution(int id)
    {
        lock (_gate)
        {
            return _contributions.FirstOrDefault(item => item.Id == id);
        }
    }

    public Contribution AddContribution(
        string developer,
        ContributionType type,
        decimal effort,
        DateOnly workDate,
        string? evidenceLink)
    {
        lock (_gate)
        {
            var contribution = new Contribution(
                ++_nextContributionId,
                developer,
                type,
                effort,
                workDate,
                QuarterFor(workDate),
                evidenceLink);

            _contributions.Add(contribution);
            return contribution;
        }
    }

    public bool DeleteContribution(int id)
    {
        lock (_gate)
        {
            return _contributions.RemoveAll(item => item.Id == id) > 0;
        }
    }

    public List<Review> GetReviews()
    {
        lock (_gate)
        {
            return _reviews.ToList();
        }
    }

    public Review AddReview(
        string fromUser,
        string toUser,
        ReviewDirection direction,
        int rating,
        string? comment,
        string period)
    {
        lock (_gate)
        {
            var review = new Review(++_nextReviewId, fromUser, toUser, direction, rating, comment, period);
            _reviews.Add(review);
            return review;
        }
    }

    public List<ReviewPeriod> GetPeriods()
    {
        lock (_gate)
        {
            return _periods.ToList();
        }
    }

    public ReviewPeriod? FindPeriod(string label)
    {
        lock (_gate)
        {
            return _periods.FirstOrDefault(period =>
                period.Label.Equals(label, StringComparison.OrdinalIgnoreCase));
        }
    }

    private string QuarterFor(DateOnly workDate) =>
        _periods.FirstOrDefault(period => workDate >= period.StartDate && workDate <= period.EndDate)?.Label
        ?? "Unassigned";
}
