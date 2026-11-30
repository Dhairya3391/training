// Enums mirror the MySQL ENUM columns. ToString() gives back exactly
// what the database stores.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public enum EnmEmployeeRole
{
    JrDeveloper,
    SrDeveloper,
    TeamLead,
    AssistantProjectLead,
    ProjectLead,
    ProjectArchitect
}

public enum EnmWorkType
{
    Development,
    Testing,
    Documentation,
    Design,
    Other
}

public enum EnmReviewDirection
{
    Upward,
    Downward,
    Peer
}
