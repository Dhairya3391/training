// Module: abstraction demo, team lead role
// Purpose: bonus rule for a lead, judged on team rating rather than own hours
// Description: second Employee implementation, personal effort is intentionally ignored
// Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// A team lead - bonus is judged on team rating alone, not personal effort.
/// </summary>
public class TeamLead(string name) : Employee(name)
{
    #region Public Methods

    /// <summary>
    /// Team lead bonus rule - only looks at rating, since a lead's
    /// job is mostly reviewing/unblocking others, not logging their own hours.
    /// </summary>
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        var eligible = averageRatingReceived >= 4.2;
        return $"{Name} (TeamLead): {(eligible ? "eligible" : "not eligible")} - needs a 4.2+ team rating.";
    }

    #endregion
}
