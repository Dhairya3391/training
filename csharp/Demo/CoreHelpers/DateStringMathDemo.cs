// Module: Date, String and Math demo
// Purpose: cover one useful call from each class against portal examples
// Description: work date to quarter, name cleanup, effort rounding.
// Original Author: dhairya
namespace AppraisalPortal.Training.CoreHelpers;

/// <summary>
/// One-liners the report code leans on: date to quarter, messy name to
/// clean name, raw effort to rounded effort. Short file on purpose.
/// </summary>
public static class DateStringMathDemo
{
    #region Public Methods

    /// <summary>
    /// Shows one call per class. Called from Program.cs, once at startup.
    /// Process: maps 2026-05-12 to its quarter, trims a padded name,
    /// rounds 4.567 to 2 decimals.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Date / String / Math");

        // Date: which quarter does this work date fall in?
        // Worked example: month 5 -> (5-1)/3+1 = 2, so Q2.
        var workDate = new DateTime(2026, 5, 12);
        var quarter = (workDate.Month - 1) / 3 + 1;
        Console.WriteLine($"{workDate:yyyy-MM-dd} falls in Q{quarter}");

        // String: tidy a name typed with extra spaces / mixed case.
        var raw = "  ajay  "; // string with padding, e.g. '  ajay  '
        Console.WriteLine($"cleaned: '{raw.Trim().ToUpper()}'");

        // Math: round total effort to 2 decimals for the report.
        Console.WriteLine($"rounded effort: {Math.Round(4.567m, 2)}");

        Console.WriteLine();
    }

    #endregion
}
