using System.Text;

// Module: base library demo
// Purpose: show the three everyday helpers report code leans on
// Description: StringBuilder for lines, Convert for ids, TimeSpan for the quarter countdown
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Runs the base-library demo and prints the result.
/// Real-life use: building report lines, parsing ids from query
/// strings, and stamping createdAt times.
/// </summary>
public static class BaseLibraryDemo
{
    #region Public Methods

    /// <summary>
    /// One example each from StringBuilder, Convert, and
    /// DateTime/TimeSpan. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Base Library");

        // StringBuilder: build a report line without string garbage.
        var line = new StringBuilder().Append("ajay").Append(" logged ").Append(4.5m).ToString();
        Console.WriteLine($"built: {line}");

        // Convert: query string "3" to int id.
        Console.WriteLine($"parsed id: {Convert.ToInt32("3")}");

        // DateTime + TimeSpan: days left in the quarter.
        var today = new DateTime(2026, 5, 12);
        var quarterEnd = new DateTime(2026, 6, 30);
        Console.WriteLine($"days left in quarter: {(quarterEnd - today).Days}");

        Console.WriteLine();
    }

    #endregion
}
