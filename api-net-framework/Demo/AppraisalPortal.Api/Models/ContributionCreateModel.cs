using System.ComponentModel.DataAnnotations;

namespace AppraisalPortal.Api;

/// <summary>Create-contribution payload. Data annotations = validation rules (effort 0.5-24, required fields).</summary>
public class ContributionCreateModel
{
    [Required]
    [Range(0.5, 24)]
    public decimal Effort { get; set; }

    [Required]
    public string Developer { get; set; } = string.Empty;

    [Required]
    public enmContributionType Type { get; set; }

    public DateTime WorkDate { get; set; }

    public string? EvidenceLink { get; set; }
}
