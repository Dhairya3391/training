// Module: Contribution
// Purpose: represents a persisted contribution.
// Description: part of the appraisal portal API.
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public sealed class Contribution
{
    public Contribution(
        int id,
        string developer,
        ContributionType type,
        decimal effort,
        DateOnly workDate,
        string quarter,
        string? evidenceLink)
    {
        Id = id;
        Developer = developer;
        Type = type;
        Effort = effort;
        WorkDate = workDate;
        Quarter = quarter;
        EvidenceLink = evidenceLink;
    }

    public int Id { get; init; }
    public string Developer { get; init; }
    public ContributionType Type { get; init; }
    public decimal Effort { get; init; }
    public DateOnly WorkDate { get; init; }
    public string Quarter { get; init; }
    public string? EvidenceLink { get; init; }
}
