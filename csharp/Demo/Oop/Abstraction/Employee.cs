namespace AppraisalPortal.Training.Oop.Abstraction;

// this is my attempt at "abstraction" - Employee says every employee type
// HAS to have a DescribeBonusEligibility method, but doesn't say how. each
// role figures that out on its own in Developer.cs / TeamLead.cs. also
// `new Employee("x")` on its own won't compile since it's abstract, which
// makes sense - what would a plain "Employee" bonus rule even mean.
public abstract class Employee
{
    public string Name { get; }

    protected Employee(string name) => Name = name;

    public abstract string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived);
}
