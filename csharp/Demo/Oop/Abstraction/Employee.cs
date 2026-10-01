// Module: abstraction demo, base class
// Purpose: force every employee type to define its own bonus rule
// Description: abstract Employee plus Developer, TeamLead and a sealed locked period
// Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// This is my attempt at "abstraction" - Employee says every employee type
/// HAS to have a way to describe bonus eligibility, but doesn't say how.
/// each role figures that out on its own in Developer.cs / TeamLead.cs.
/// also <c>new Employee("x")</c> on its own won't compile since it's
/// abstract, which makes sense - what would a plain "Employee" bonus rule
/// even mean.
/// </summary>
public abstract class Employee
{
    #region Public Properties

    /// <summary>
    /// The employee's name, set once in the constructor.
    /// </summary>
    public string Name { get; }

    #endregion

    #region Constructors

    /// <summary>
    /// Base constructor, only callable from a derived class
    /// (Employee itself can't be instantiated).
    /// </summary>
    protected Employee(string name) => Name = name;

    #endregion

    #region Public Methods

    /// <summary>
    /// Each role decides its own bonus rule - Developer and
    /// TeamLead both override this differently. Units come straight from
    /// the database: contribution.effort hours and review.rating average.
    /// </summary>
    public abstract string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived);

    #endregion
}
