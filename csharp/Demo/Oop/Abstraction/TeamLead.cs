namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// A team lead - bonus is judged on team rating alone, not personal effort.
/// </summary>
public class TeamLead(string name) : Employee(name)
{
    #region Public Methods

    /// <summary>
    /// Purpose: team lead bonus rule - only looks at rating, since a lead's
    /// job is mostly reviewing/unblocking others, not logging their own hours.
    /// </summary>
    /// <param name="totalEffortLogged">hours logged in the quarter (unused for this role)</param>
    /// <param name="averageRatingReceived">average rating received</param>
    /// <returns>a human-readable eligibility message</returns>
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        // leads are judged on team rating alone, not personal effort hours.
        var eligible = averageRatingReceived >= 4.2;
        return $"{Name} (TeamLead): {(eligible ? "eligible" : "not eligible")} - needs a 4.2+ team rating.";
    }

    #endregion
}
