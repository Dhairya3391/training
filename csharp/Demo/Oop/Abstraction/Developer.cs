// Module: abstraction demo, developer role
// Purpose: bonus rule for a regular developer, effort plus rating
// Description: one of the two Employee implementations, see Employee.cs for the contract
// Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// A regular developer - bonus depends on both effort logged and rating.
/// </summary>
public class Developer(string name) : Employee(name)
{
    #region Public Methods

    /// <summary>
    /// Developer bonus rule - needs both effort and rating to
    /// clear the bar. Units match the base class: hours and average rating.
    /// </summary>
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        var eligible = totalEffortLogged >= 20 && averageRatingReceived >= 4.0;
        return $"{Name} (Developer): {(eligible ? "eligible" : "not eligible")} - needs 20h effort and a 4.0+ rating.";
    }

    #endregion
}
