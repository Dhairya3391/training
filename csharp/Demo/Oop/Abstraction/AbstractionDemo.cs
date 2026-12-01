// Module: abstraction demo runner
// Purpose: run bonus examples for both roles plus the sealed period
// Description: entry point for this topic, called once from Program.cs.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// Ties the abstraction files together: two bonus rules through one base
/// type, plus the sealed period print.
/// </summary>
public static class AbstractionDemo
{
    #region Public Methods

    /// <summary>
    /// Runs the topic. Called from Program.cs, once at startup.
    /// Process: builds a Developer + TeamLead behind Employee[], asks each
    /// for eligibility, then prints one locked quarter.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Abstraction");

        Employee[] employees =
        [
            new Developer("ajay"),
            new TeamLead("hardd"),
        ];

        Console.WriteLine(employees[0].DescribeBonusEligibility(22.5m, 4.5));
        Console.WriteLine(employees[1].DescribeBonusEligibility(0m, 4.0));
        Console.WriteLine(new LockedReviewPeriod("Q4 FY26"));

        Console.WriteLine();
    }

    #endregion
}
