namespace AppraisalPortal.Api
{
    /// <summary>Employee role used across the portal (mirrors the MySQL role column). Serialized as a name by Json.NET.</summary>
    public enum enmEmployeeRole
    {
        JuniorDeveloper = 1,
        SeniorDeveloper = 2,
        TeamLead = 3,
        AssistantProjectLead = 4,
        ProjectLead = 5,
        Architect = 6
    }

    /// <summary>Contribution type enum, serialized as a string by the Json.NET StringEnumConverter.</summary>
    public enum enmContributionType
    {
        Development = 1,
        Testing = 2,
        CodeReview = 3,
        Documentation = 4,
        Research = 5,
        Other = 6
    }

    /// <summary>Review direction enum (upward/downward/peer).</summary>
    public enum enmReviewDirection
    {
        Upward = 1,
        Downward = 2,
        Peer = 3
    }
}
