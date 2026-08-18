namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// Runs the abstraction (and sealed class) demo and prints the result to
/// the console.
/// </summary>
public static class AbstractionDemo
{
    #region Public Methods

    /// <summary>
    /// Purpose: entry point for this topic's demo, called once from
    /// Program.cs. Not called from a GUI - console training demo only.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("== Abstraction ==");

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
