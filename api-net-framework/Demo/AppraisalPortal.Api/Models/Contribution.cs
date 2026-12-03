using System.Diagnostics;

namespace AppraisalPortal.Api;

/// <summary>Contribution entity. [DebuggerDisplay] is the data-inspector hook for debugging.</summary>
[DebuggerDisplay("Developer: {Developer} Type: {Type} Effort: {Effort}h")]
public class Contribution
{
    public int Id { get; set; }
    public string Developer { get; set; } = string.Empty;
    public enmContributionType Type { get; set; }
    public decimal Effort { get; set; }
    public DateTime WorkDate { get; set; }
    public string Quarter { get; set; } = string.Empty;
    public string? EvidenceLink { get; set; }
}
