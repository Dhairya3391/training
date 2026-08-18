namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// A regular developer - bonus depends on both effort logged and rating.
/// </summary>
public class Developer(string name) : Employee(name)
{
    #region Public Methods

    /// <summary>
    /// Purpose: developer bonus rule - needs both effort and rating to
    /// clear the bar.
    /// </summary>
    /// <param name="totalEffortLogged">hours logged in the quarter</param>
    /// <param name="averageRatingReceived">average rating received</param>
    /// <returns>a human-readable eligibility message</returns>
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        var eligible = totalEffortLogged >= 20 && averageRatingReceived >= 4.0;
        return $"{Name} (Developer): {(eligible ? "eligible" : "not eligible")} - needs 20h effort and a 4.0+ rating.";
    }

    #endregion
}
