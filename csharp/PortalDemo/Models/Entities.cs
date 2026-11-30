// Database entities with OrmLite attributes. Each maps to a table
// in appraisal_portal.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using ServiceStack.DataAnnotations;

[Alias("employee")]
public class PortalEmployee
{
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Unique]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    public int? ManagerId { get; set; }
}

[Alias("reviewPeriod")]
public class PortalPeriod
{
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    [Required]
    public string QuarterLabel { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public bool IsLocked { get; set; }
}

[Alias("contribution")]
public class PortalContribution
{
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    [Required]
    public int DeveloperId { get; set; }

    [Required]
    public string WorkType { get; set; } = string.Empty;

    [Required]
    public decimal Effort { get; set; }

    [Required]
    public DateTime WorkDate { get; set; }

    public string? EvidenceLink { get; set; }

    [Required]
    public int PeriodId { get; set; }
}

[Alias("review")]
public class PortalReview
{
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    [Required]
    public int FromEmployeeId { get; set; }

    [Required]
    public int ToEmployeeId { get; set; }

    [Required]
    public string Direction { get; set; } = string.Empty;

    public string? Comment { get; set; }

    [Required]
    public int Rating { get; set; }

    [Required]
    public int PeriodId { get; set; }
}

[Alias("appUser")]
public class PortalUser
{
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    [Unique]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
}
