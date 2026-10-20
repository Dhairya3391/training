using System.Text.Json;
using AppraisalPortal.Training.Advanced;
using AppraisalPortal.Training.Enums;

// Module: complete demo, end to end appraisal flow
// Purpose: tie the module together, role to quarter to totals to JSON
// Description: enum role, pure quarter function, LINQ totals, JSON export in one run
// Author: dhairya
namespace AppraisalPortal.Training.CompleteDemo;

/// <summary>
/// The final demo: ties the module together. A contribution is
/// created with a typed role (enum), stamped into its quarter
/// (date logic), summed per developer (LINQ), and exported (JSON).
/// </summary>
public static class CompleteDemo
{
    #region Public Methods

    /// <summary>
    /// Maps a work date to its quarter label, so 2026-05-12 becomes Q1 FY27.
    /// Pure function so the API and the report can share it.
    /// </summary>
    public static string ToQuarter(DateTime date)
    {
        var q = (date.Month - 1) / 3 + 1;
        var fy = date.Month >= 4 ? date.Year - 2000 + 1 : date.Year - 2000;
        return $"Q{q} FY{fy:D2}";
    }

    /// <summary>
    /// Runs the end-to-end flow and prints the appraisal
    /// summary. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Complete Demo");

        var contributions = new List<ContributionRecord>
        {
            new() { Developer = "ajay", Effort = 4.5m },
            new() { Developer = "ajay", Effort = 1.5m },
            new() { Developer = "khushi", Effort = 3.0m }
        };

        const enmEmployeeRole role = enmEmployeeRole.SrDeveloper;
        Console.WriteLine($"role (enum): {role}");

        var workDate = new DateTime(2026, 5, 12);
        Console.WriteLine($"Work date {workDate:yyyy-MM-dd} belongs to {ToQuarter(workDate)}");

        var totals = contributions
            .GroupBy(c => c.Developer)
            .Select(g => new { Developer = g.Key, Total = g.Sum(c => c.Effort) })
            .OrderBy(x => x.Developer);
        foreach (var t in totals)
            Console.WriteLine($"{t.Developer}: {t.Total}");

        Console.WriteLine($"json: {JsonSerializer.Serialize(contributions)}");

        Console.WriteLine();
    }

    #endregion
}
