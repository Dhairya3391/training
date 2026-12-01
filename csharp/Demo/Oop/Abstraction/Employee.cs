// Module: abstraction demo, base class
// Purpose: force every employee type to define its own bonus rule
// Description: abstract Employee plus Developer, TeamLead and a sealed
//   locked period live in this folder.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// My take on abstraction: Employee says every role MUST describe bonus
/// eligibility, but never says how. Developer and TeamLead each answer
/// differently. Also, new Employee("x") won't compile since it's abstract —
/// which feels right, a plain "Employee" bonus rule would mean nothing.
/// </summary>
public abstract class Employee
{
    #region Public Properties

    /// <summary>
    /// Employee name. Possible values: any string, e.g. 'ajay'.
    /// Set once via the constructor.
    /// </summary>
    public string Name { get; }

    #endregion

    #region Constructors

    /// <summary>
    /// Base constructor, callable only from a derived class.
    /// </summary>
    /// <param name="name">string, employee name, e.g. 'ajay'.</param>
    protected Employee(string name) => Name = name;

    #endregion

    #region Public Methods

    /// <summary>
    /// Each role's bonus rule. Called from AbstractionDemo.Run through the
    /// base type. Process is role-specific — see the overrides.
    /// </summary>
    /// <param name="totalEffortLogged">decimal hours from
    /// contribution.effort, e.g. 22.5m.</param>
    /// <param name="averageRatingReceived">double average of review.rating,
    /// e.g. 4.5.</param>
    /// <returns>string eligibility sentence naming the role and the rule,
    /// e.g. "ajay (Developer): eligible - needs 20h effort ...".</returns>
    public abstract string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived);

    #endregion
}
