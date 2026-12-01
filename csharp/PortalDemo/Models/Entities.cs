// Module: Models / Entities
// Purpose: OrmLite-mapped rows for the five appraisal_portal tables.
// Description: I keep table/column mapping here and SQL in the contexts,
//   so a schema rename touches one file. Alias names must stay in sync
//   with MySqlContext.ResetSchema() and CrudDemo.ResetSchema().
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using ServiceStack.DataAnnotations;

/// <summary>
/// One employee row. Overall tasks: hold identity + role + reporting
/// line used by reviews, grids and permission checks.
/// </summary>
[Alias("employee")]
public class PortalEmployee
{
    #region Public Properties

    /// <summary>Auto-increment PK. Example: 3 (ajay).</summary>
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    /// <summary>Display name, unique per demo seed. Example: "sneha".</summary>
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>Login + contact mail, UNIQUE in DB. Example: "sneha@mail.com".</summary>
    [Required]
    [Unique]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Role string, not FK. Possible values: JrDeveloper, SrDeveloper,
    /// TeamLead, AssistantProjectLead, ProjectLead, ProjectArchitect
    /// (see EnmEmployeeRole). Example: "JrDeveloper".
    /// </summary>
    [Required]
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// Direct manager's employee id, null for the top lead.
    /// Example: sneha.ManagerId = 3 (ajay); dhairya.ManagerId = null.
    /// </summary>
    public int? ManagerId { get; set; }

    #endregion
}

/// <summary>
/// One review quarter. Overall tasks: bound contributions/reviews to a
/// date window and freeze them via IsLocked once appraised.
/// </summary>
[Alias("reviewPeriod")]
public class PortalPeriod
{
    #region Public Properties

    /// <summary>Auto-increment PK. Example: 1 (Q1 FY27).</summary>
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    /// <summary>Human label, e.g. "Q1 FY27", "Q2 FY27".</summary>
    [Required]
    public string QuarterLabel { get; set; } = string.Empty;

    /// <summary>Inclusive start. Example: 2026-04-01 for Q1 FY27.</summary>
    [Required]
    public DateTime StartDate { get; set; }

    /// <summary>Inclusive end. Example: 2026-06-30 for Q1 FY27.</summary>
    [Required]
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Flag: true blocks new contributions/reviews (contexts throw
    /// QuarterLockedException). Possible values: true (frozen),
    /// false (open). Example: false while Q2 is being logged.
    /// </summary>
    [Required]
    public bool IsLocked { get; set; }

    #endregion
}

/// <summary>
/// One logged work item. Overall tasks: carry billable effort + proof
/// link for reports and the team grid.
/// </summary>
[Alias("contribution")]
public class PortalContribution
{
    #region Public Properties

    /// <summary>Auto-increment PK. Example: 42.</summary>
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    /// <summary>FK to employee.id who did the work. Example: ajay = 3.</summary>
    [Required]
    public int DeveloperId { get; set; }

    /// <summary>
    /// Work bucket. Possible values: Development, Testing,
    /// Documentation, Design, Other (see EnmWorkType).
    /// Example: "Development".
    /// </summary>
    [Required]
    public string WorkType { get; set; } = string.Empty;

    /// <summary>Hours, DECIMAL(5,2). Must be &gt; 0. Example: 4.50m.</summary>
    [Required]
    public decimal Effort { get; set; }

    /// <summary>Date work happened; decides PeriodId. Example: 2026-05-12.</summary>
    [Required]
    public DateTime WorkDate { get; set; }

    /// <summary>Optional proof URL, null when none. Example demo seed uses picsum URLs.</summary>
    public string? EvidenceLink { get; set; }

    /// <summary>FK to reviewPeriod.id derived from WorkDate. Example: 1.</summary>
    [Required]
    public int PeriodId { get; set; }

    #endregion
}

/// <summary>
/// One 360 feedback row. Overall tasks: store rater/ratee + rating used
/// by the appraisal averages.
/// </summary>
[Alias("review")]
public class PortalReview
{
    #region Public Properties

    /// <summary>Auto-increment PK.</summary>
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    /// <summary>FK to employee.id giving the review. Example: sneha's id.</summary>
    [Required]
    public int FromEmployeeId { get; set; }

    /// <summary>FK to employee.id receiving it. Example: ajay's id.</summary>
    [Required]
    public int ToEmployeeId { get; set; }

    /// <summary>
    /// Derived from org chart, never typed. Possible values: Upward
    /// (junior-&gt;senior), Downward (manager-&gt;report), Peer (same level).
    /// Example: "Upward".
    /// </summary>
    [Required]
    public string Direction { get; set; } = string.Empty;

    /// <summary>Free text, may hold AES blob. Null allowed. Example: "solid work".</summary>
    public string? Comment { get; set; }

    /// <summary>Stars 1-5 inclusive. Services reject anything outside. Example: 5.</summary>
    [Required]
    public int Rating { get; set; }

    /// <summary>FK to reviewPeriod.id under appraisal. Example: 1.</summary>
    [Required]
    public int PeriodId { get; set; }

    #endregion
}

/// <summary>
/// Login row separate from employee so HR data and credentials evolve
/// independently. Overall tasks: map username to employee + hash.
/// </summary>
[Alias("appUser")]
public class PortalUser
{
    #region Public Properties

    /// <summary>Auto-increment PK.</summary>
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    /// <summary>FK to employee.id this login belongs to. Example: sneha's id.</summary>
    [Required]
    public int EmployeeId { get; set; }

    /// <summary>UNIQUE login name. Example: "sneha".</summary>
    [Required]
    [Unique]
    public string Username { get; set; } = string.Empty;

    /// <summary>Salted hash (salt:hash hex), never plain text. Example: "A3F9...:C41D...".</summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    #endregion
}
