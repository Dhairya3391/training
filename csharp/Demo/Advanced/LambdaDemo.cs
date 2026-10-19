// Module: lambda expressions demo
// Purpose: filter the effort list without writing a named method
// Description: one lambda held in a variable, one passed straight into FindAll
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Runs the lambda demo and prints the result.
/// Real-life use: quick filters on the contributions list, e.g.
/// "only ajay's rows" before summing effort.
/// </summary>
public static class LambdaDemo
{
    #region Public Methods

    /// <summary>
    /// Shows a lambda assigned to a Func plus one passed
    /// inline to List.FindAll. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Lambda");

        Func<decimal, decimal, decimal> addEffort = (a, b) => a + b;
        Console.WriteLine($"4.5 + 3.0 = {addEffort(4.5m, 3.0m)}");

        var efforts = new List<decimal> { 4.5m, 3.0m, 1.5m };
        var big = efforts.FindAll(e => e >= 3.0m);
        Console.WriteLine($"efforts >= 3: {string.Join(", ", big)}");

        Console.WriteLine();
    }

    #endregion
}
