// Module: abstraction demo, team lead role
// Purpose: bonus rule for a lead, judged on team rating not own hours
// Description: second Employee implementation; personal effort is
//   intentionally ignored.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// Team lead. Bonus rests on team rating alone — a lead's job is reviewing
/// and unblocking, not logging their own hours, so effort is ignored here.
/// </summary>
public class TeamLead(string name) : Employee(name)
{
    #region Public Methods

    /// <summary>
    /// Lead bonus rule: 4.2+ team rating, effort unused.
    /// Called from AbstractionDemo.Run via the Employee base type.
    /// Process: single rating check, formats an eligible/not sentence.
    /// Worked example: (0m, 4.0) fails the 4.2 bar, so not eligible.
    /// </summary>
    /// <param name="totalEffortLogged">decimal hours, accepted but ignored,
    /// e.g. 0m.</param>
    /// <param name="averageRatingReceived">double team rating, e.g. 4.0.</param>
    /// <returns>string like "hardd (TeamLead): not eligible - needs a 4.2+
    /// team rating."</returns>
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        var eligible = averageRatingReceived >= 4.2;
        return $"{Name} (TeamLead): {(eligible ? "eligible" : "not eligible")} - needs a 4.2+ team rating.";
    }

    #endregion
}
