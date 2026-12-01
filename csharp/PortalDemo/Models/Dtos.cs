// Module: Models / Dtos
// Purpose: Shapes that cross layer boundaries (requests, rows, reports).
// Description: Requests come from the "forms", records/rows go back to
//   callers. XmlReportDto stays a mutable class because XmlSerializer
//   needs a parameterless ctor; the appraisal row can stay a record
//   since it is only ever serialized to JSON.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// One appraisal report line. Overall tasks: carry pre-averaged effort
/// + rating per developer for a quarter so callers just print.
/// </summary>
/// <param name="DeveloperName">Example: "ajay".</param>
/// <param name="TotalEffort">Summed hours, DECIMAL precision. Example: 4.50m.</param>
/// <param name="AvgRating">Rounded to 2 dp, 0 when no reviews. Example: 4.5.</param>
/// <param name="ReviewCount">How many reviews built the average. Example: 2.</param>
public record AppraisalReportRecord(
    string DeveloperName,
    decimal TotalEffort,
    double AvgRating,
    int ReviewCount);

/// <summary>
/// One team-grid line for a manager's direct/indirect view.
/// Overall tasks: flatten contribution + developer name for display.
/// </summary>
public class TeamGridRow
{
    #region Public Properties

    /// <summary>Resolved via employee id. Example: "khushi".</summary>
    public string DeveloperName { get; set; } = string.Empty;

    /// <summary>Possible values: Development, Testing, Documentation, Design, Other.</summary>
    public string WorkType { get; set; } = string.Empty;

    /// <summary>Hours for this row. Example: 3.00m.</summary>
    public decimal Effort { get; set; }

    /// <summary>Date work happened. Example: 2026-06-25.</summary>
    public DateTime WorkDate { get; set; }

    #endregion
}

/// <summary>
/// Form payload to log work. Overall tasks: carry unvalidated user input
/// into ContributionService, which derives PeriodId itself.
/// </summary>
public class CreateContributionRequest
{
    #region Public Properties

    /// <summary>Who did it; int &gt; 0. Example: sneha's id.</summary>
    public int DeveloperId { get; set; }

    /// <summary>Possible values like EnmWorkType. Example: "Development".</summary>
    public string WorkType { get; set; } = string.Empty;

    /// <summary>Hours, must be &gt; 0. Example: 3.0m.</summary>
    public decimal Effort { get; set; }

    /// <summary>Decides the quarter (must fall inside some period). Example: 2026-06-25.</summary>
    public DateTime WorkDate { get; set; }

    /// <summary>Optional proof link, null ok. Example: null in flow demo.</summary>
    public string? EvidenceLink { get; set; }

    #endregion
}

/// <summary>
/// Form payload to give a review. Overall tasks: carry rater/ratee +
/// score; direction is resolved server-side.
/// </summary>
public class CreateReviewRequest
{
    #region Public Properties

    /// <summary>Rater id, must differ from ToEmployeeId. Example: sneha's id.</summary>
    public int FromEmployeeId { get; set; }

    /// <summary>Ratee id. Example: ajay's id.</summary>
    public int ToEmployeeId { get; set; }

    /// <summary>Optional text. Example: "walked me through setup".</summary>
    public string? Comment { get; set; }

    /// <summary>Stars 1-5 inclusive. Example: 5.</summary>
    public int Rating { get; set; }

    /// <summary>Quarter under review. Example: 1 (Q1 FY27).</summary>
    public int PeriodId { get; set; }

    #endregion
}

/// <summary>
/// Login form payload. Overall tasks: carry raw credentials (plain here,
/// hashed only after CryptoHelper runs).
/// </summary>
public class LoginRequest
{
    #region Public Properties

    /// <summary>Example: "sneha".</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>Plain password attempt, never stored. Example: "secret123".</summary>
    public string Password { get; set; } = string.Empty;

    #endregion
}

/// <summary>
/// Tiny XML-shaped report sample. Overall tasks: prove XmlSerializer output
/// in PortalFlow.Leftovers; needs a mutable class with a default ctor.
/// </summary>
public class XmlReportDto
{
    #region Public Properties

    /// <summary>Example: "ajay".</summary>
    public string DeveloperName { get; set; } = string.Empty;

    /// <summary>Example: 4.5m.</summary>
    public decimal TotalEffort { get; set; }

    /// <summary>Example: 4.5.</summary>
    public double AvgRating { get; set; }

    /// <summary>Example: 2.</summary>
    public int ReviewCount { get; set; }

    #endregion
}
