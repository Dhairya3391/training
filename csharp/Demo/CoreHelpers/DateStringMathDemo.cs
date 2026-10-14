// Module: Date, String and Math demo
// Purpose: cover one useful call from each class against portal examples
// Description: work date to quarter, name cleanup, effort rounding
// Author: dhairya
namespace AppraisalPortal.Training.CoreHelpers;

/// <summary>
/// Runs the Date / String / Math demo and prints the result.
/// Real-life use: work_date to quarter mapping, cleaning up names,
/// rounding effort hours for the appraisal report.
/// </summary>
public static class DateStringMathDemo
{
    #region Public Methods

    /// <summary>
    /// Shows one useful call from each class. Called once
    /// from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Date / String / Math");

        // Date: which quarter does this work date fall in?
        var workDate = new DateTime(2026, 5, 12);
        var quarter = (workDate.Month - 1) / 3 + 1;
        Console.WriteLine($"{workDate:yyyy-MM-dd} falls in Q{quarter}");

        // String: tidy a name typed with extra spaces / mixed case.
        var raw = "  ajay  ";
        Console.WriteLine($"cleaned: '{raw.Trim().ToUpper()}'");

        // Math: round total effort to 2 decimals for the report.
        Console.WriteLine($"rounded effort: {Math.Round(4.567m, 2)}");

        Console.WriteLine();
    }

    #endregion
}
