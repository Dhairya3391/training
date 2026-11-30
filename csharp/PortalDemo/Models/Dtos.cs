// DTOs and records for data transfer between layers.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

// Immutable record for the appraisal report. Records are perfect for
// read-only data that gets passed around and compared by value.
public record AppraisalReportRecord(
    string DeveloperName,
    decimal TotalEffort,
    double AvgRating,
    int ReviewCount);

// DTO for the team grid. Mutable because the grid edits it.
public class TeamGridRow
{
    public string DeveloperName { get; set; } = string.Empty;
    public string WorkType { get; set; } = string.Empty;
    public decimal Effort { get; set; }
    public DateTime WorkDate { get; set; }
}

// DTO for creating a contribution. The form posts this.
public class CreateContributionRequest
{
    public int DeveloperId { get; set; }
    public string WorkType { get; set; } = string.Empty;
    public decimal Effort { get; set; }
    public DateTime WorkDate { get; set; }
    public string? EvidenceLink { get; set; }
}

// DTO for creating a review. The form posts this.
public class CreateReviewRequest
{
    public int FromEmployeeId { get; set; }
    public int ToEmployeeId { get; set; }
    public string? Comment { get; set; }
    public int Rating { get; set; }
    public int PeriodId { get; set; }
}

// DTO for login. The login form posts this.
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// Simple DTO for XML serialization. XmlSerializer needs a parameterless
// constructor, so records do not work here.
public class XmlReportDto
{
    public string DeveloperName { get; set; } = string.Empty;
    public decimal TotalEffort { get; set; }
    public double AvgRating { get; set; }
    public int ReviewCount { get; set; }
}
