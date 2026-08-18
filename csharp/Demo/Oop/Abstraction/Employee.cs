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
    /// Purpose: base constructor, only callable from a derived class
    /// (Employee itself can't be instantiated).
    /// </summary>
    /// <param name="name">the employee's name</param>
    protected Employee(string name) => Name = name;

    #endregion

    #region Public Methods

    /// <summary>
    /// Purpose: each role decides its own bonus rule - Developer and
    /// TeamLead both override this differently.
    /// </summary>
    /// <param name="totalEffortLogged">hours logged in the quarter, from contribution.effort</param>
    /// <param name="averageRatingReceived">average rating from review.rating</param>
    /// <returns>a human-readable eligibility message</returns>
    public abstract string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived);

    #endregion
}
