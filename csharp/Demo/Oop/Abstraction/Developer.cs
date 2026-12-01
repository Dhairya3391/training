// Module: abstraction demo, developer role
// Purpose: bonus rule for a regular developer, effort plus rating
// Description: one of the two Employee implementations; see Employee.cs
//   for the contract.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// Regular developer. Bonus needs both effort and rating to clear the bar.
/// </summary>
public class Developer(string name) : Employee(name)
{
    #region Public Methods

    /// <summary>
    /// Developer bonus rule: 20h+ effort AND 4.0+ rating.
    /// Called from AbstractionDemo.Run via the Employee base type.
    /// Process: checks both thresholds, formats an eligible/not sentence.
    /// Worked example: (22.5m, 4.5) passes both, so eligible.
    /// </summary>
    /// <param name="totalEffortLogged">decimal hours, e.g. 22.5m.</param>
    /// <param name="averageRatingReceived">double average rating,
    /// e.g. 4.5.</param>
    /// <returns>string like "ajay (Developer): eligible - needs 20h effort
    /// and a 4.0+ rating."</returns>
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        var eligible = totalEffortLogged >= 20 && averageRatingReceived >= 4.0;
        return $"{Name} (Developer): {(eligible ? "eligible" : "not eligible")} - needs 20h effort and a 4.0+ rating.";
    }

    #endregion
}
