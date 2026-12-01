// Module: lambda expressions demo
// Purpose: filter the effort list without writing a named method
// Description: one lambda held in a local function, one passed straight
//   into FindAll.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Lambdas for quick list work — the "only ajay's rows before summing"
/// kind of filter. Two shapes here: assigned vs inline.
/// </summary>
public static class LambdaDemo
{
    #region Public Methods

    /// <summary>
    /// Adds two efforts, then filters a list inline. Called from Program.cs.
    /// Process: local AddEffort(4.5, 3.0), then FindAll with e =&gt; e
    /// &gt;= 3.0m over [4.5, 3.0, 1.5], print both.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Lambda");

        // Local add, e.g. AddEffort(4.5m, 3.0m) = 7.5m. Named local on
        // purpose so the lambda-vs-method contrast is visible below.
        decimal AddEffort(decimal a, decimal b) => a + b;

        Console.WriteLine($"4.5 + 3.0 = {AddEffort(4.5m, 3.0m)}");

        var efforts = new List<decimal> { 4.5m, 3.0m, 1.5m };

        // Inline predicate: keep efforts at or above 3.0h.
        var big = efforts.FindAll(e => e >= 3.0m);
        Console.WriteLine($"efforts >= 3: {string.Join(", ", big)}");

        Console.WriteLine();
    }

    #endregion
}
