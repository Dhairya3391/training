// Module: base library demo
// Purpose: the three everyday helpers report code leans on
// Description: StringBuilder for lines, Convert for ids, TimeSpan for the
//   quarter countdown.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

using System.Text;

/// <summary>
/// BCL greatest hits for this codebase: build report lines without string
/// garbage, parse ids out of query strings, count days left in the quarter.
/// </summary>
public static class BaseLibraryDemo
{
    #region Public Methods

    /// <summary>
    /// One example per helper. Called from Program.cs, once at startup.
    /// Process: StringBuilder appends a report line, Convert parses "3",
    /// TimeSpan subtracts 2026-05-12 from 2026-06-30 (49 days).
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
        // Worked example: 2026-06-30 minus 2026-05-12 = 49 days.
        var today = new DateTime(2026, 5, 12);
        var quarterEnd = new DateTime(2026, 6, 30);
        Console.WriteLine($"days left in quarter: {(quarterEnd - today).Days}");

        Console.WriteLine();
    }

    #endregion
}
