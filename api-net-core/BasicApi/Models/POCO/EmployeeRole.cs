// Module: role enum
// Purpose: the role a portal user holds. Drives the JWT role claim and authorization policy.
// Description: Values mirror the Appraisal Portal roles in project/scope.md.
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public enum EmployeeRole
{
    JuniorDeveloper,
    SeniorDeveloper,
    TeamLead,
    AssistantProjectLead,
    ProjectLead,
    Architect
}
