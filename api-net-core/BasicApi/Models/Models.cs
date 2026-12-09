using System.ComponentModel.DataAnnotations;

namespace BasicApi.Models;

public enum EmployeeRole
{
    JuniorDeveloper,
    SeniorDeveloper,
    TeamLead,
    AssistantProjectLead,
    ProjectLead,
    Architect
}

public enum ContributionType
{
    Development,
    Testing,
    CodeReview,
    Documentation,
    Research,
    Other
}

public enum ReviewDirection
{
    Upward,
    Downward,
    Peer
}

public sealed record PortalUser(int Id, string Username, string Password, string DisplayName, EmployeeRole Role);

public sealed record Contribution(
    int Id,
    string Developer,
    ContributionType Type,
    decimal Effort,
    DateOnly WorkDate,
    string Quarter,
    string? EvidenceLink);

public sealed record Review(
    int Id,
    string FromUser,
    string ToUser,
    ReviewDirection Direction,
    int Rating,
    string? Comment,
    string Period);

public sealed record ReviewPeriod(string Label, DateOnly StartDate, DateOnly EndDate, bool IsLocked);

public sealed class LoginRequest
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Username { get; init; } = "";

    [Required, StringLength(100, MinimumLength = 4)]
    public string Password { get; init; } = "";
}

public sealed record LoginResponse(string Token, int ExpiresInMinutes, string Role, string DisplayName);

public sealed class ContributionRequest
{
    [Required, StringLength(64, MinimumLength = 2)]
    public string Developer { get; init; } = "";

    [Required]
    public ContributionType? Type { get; init; }

    [Range(typeof(decimal), "0.5", "24")]
    public decimal Effort { get; init; }

    [Required]
    public DateOnly? WorkDate { get; init; }

    [StringLength(512)]
    public string? EvidenceLink { get; init; }
}

public sealed class ReviewRequest
{
    [Required, StringLength(64, MinimumLength = 2)]
    public string ToUser { get; init; } = "";

    [Required]
    public ReviewDirection? Direction { get; init; }

    [Range(1, 5)]
    public int Rating { get; init; }

    [StringLength(1000)]
    public string? Comment { get; init; }

    [Required, StringLength(20)]
    public string Period { get; init; } = "";
}

public sealed record MeResponse(string Username, string DisplayName, string Role);

public sealed record AppInfo(string Name, string Environment, string OpenApi, string Login);

public sealed record LifetimeResponse(Guid[] Transient, Guid Scoped, Guid Singleton);

public static class Policies
{
    public const string Leads = "Leads";
}

public static class RateLimits
{
    public const string Writes = "writes";
    public const string Login = "login";
}
