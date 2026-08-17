namespace AppraisalPortal.Training.Oop.Abstraction;

public static class AbstractionDemo
{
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
}
