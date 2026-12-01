// Module: Models / Enums
// Purpose: Single home for the string values stored in MySQL ENUM columns.
// Description: Mirrors employee.role, contribution.workType and
//   review.direction exactly, so ToString() round-trips to the DB.
//   Kept as enums (not const strings) so callers get compile-time
//   checking and IntelliSense.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Employee roles in hierarchy order. Overall task: give services
/// and permission checks one shared vocabulary instead of
/// scattered magic strings.
/// </summary>
public enum EnmEmployeeRole
{
    /// <summary>Junior dev, reports to a Sr. Example: khushi.</summary>
    JrDeveloper,
    /// <summary>Senior dev, may mentor juniors. Example: ajay.</summary>
    SrDeveloper,
    /// <summary>Owns a team, no period.lock grant. Example: hardd.</summary>
    TeamLead,
    /// <summary>Can view all reviews, still cannot lock. Seeded rarely.</summary>
    AssistantProjectLead,
    /// <summary>Only role with period.lock + user.manage. Example: dhairya.</summary>
    ProjectLead,
    /// <summary>Advisory role, same grants as AssistantProjectLead.</summary>
    ProjectArchitect
}

/// <summary>
/// Work buckets for a contribution row. Overall task: classify
/// effort so the report can group and display it.
/// </summary>
public enum EnmWorkType
{
    /// <summary>Feature work. Example: "Development", 4.5h.</summary>
    Development,
    /// <summary>Test runs, bug verification. Example: "Testing".</summary>
    Testing,
    /// <summary>Docs, wikis, readmes. Example: "Documentation".</summary>
    Documentation,
    /// <summary>Mockups, schema sketches. Example: "Design".</summary>
    Design,
    /// <summary>Catch-all when nothing else fits. Example: "Other".</summary>
    Other
}

/// <summary>
/// How reviewer relates to reviewee. Overall task: let ReviewService
/// stamp direction from the org chart instead of trusting user input.
/// </summary>
public enum EnmReviewDirection
{
    /// <summary>Junior rates a senior above them. Example: sneha -&gt; ajay.</summary>
    Upward,
    /// <summary>Manager rates someone below them. Example: ajay -&gt; sneha.</summary>
    Downward,
    /// <summary>Same level, no reporting line either way.</summary>
    Peer
}
