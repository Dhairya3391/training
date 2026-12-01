// Module: complete demo, end to end appraisal flow
// Purpose: tie the module together, role to quarter to totals to JSON
// Description: enum role, pure quarter function, LINQ totals, JSON export
//   in one run.
// Original Author: dhairya
namespace AppraisalPortal.Training.CompleteDemo;

using System.Text.Json;
using AppraisalPortal.Training.Advanced;
using AppraisalPortal.Training.Enums;

/// <summary>
/// The finale — everything combined. A contribution gets a typed role
/// (enum), a quarter stamp (date logic), per-developer totals (LINQ), and a
/// JSON export. If the earlier demos made sense in isolation, this is where
/// they click together.
/// </summary>
public static class CompleteDemo
{
    #region Public Methods

    /// <summary>
    /// Pure date-to-quarter mapping shared by API and report. Called from
    /// Run. Process: quarter from month, FY starts in April (so May 2026 is
    /// FY27). Worked example: 2026-05-12 gives Q1 FY27.
    /// </summary>
    /// <param name="date">DateTime work date. Possible values: any date,
    /// e.g. 2026-05-12.</param>
    /// <returns>string quarter label, e.g. 'Q1 FY27'.</returns>
    public static string ToQuarter(DateTime date)
    {
        // Quarter: months 1-3 -> 1, 4-6 -> 2, and so on. May (5) lands in 1
        // here because FY quarters start in April — see fy below.
        var q = (date.Month - 1) / 3 + 1;

        // FY flips in April: Apr 2026-Mar 2027 is FY27. May 2026 -> 26+1 = 27.
        var fy = date.Month >= 4 ? date.Year - 2000 + 1 : date.Year - 2000;
        return $"Q{q} FY{fy:D2}";
    }

    /// <summary>
    /// End-to-end flow. Called from Program.cs, once at startup.
    /// Process (4 steps): 1) list 3 contributions, 2) print the enum role,
    /// 3) stamp the work date via ToQuarter, GroupBy developer + Sum effort,
    /// 4) serialize the list to JSON.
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

        // Typed role for the run, e.g. SrDeveloper. Const because the demo
        // scenario is fixed, not user input.
        const EnmEmployeeRole role = EnmEmployeeRole.SrDeveloper;
        Console.WriteLine($"role (enum): {role}");

        var workDate = new DateTime(2026, 5, 12);
        Console.WriteLine($"Work date {workDate:yyyy-MM-dd} belongs to {ToQuarter(workDate)}");

        // Purpose of query: per-developer totals — the appraisal report core.
        // ajay 4.5+1.5 = 6.0, khushi 3.0, ordered by name.
        var totals = contributions
            .GroupBy(c => c.Developer)
            .Select(g => new { Developer = g.Key, Total = g.Sum(c => c.Effort) })
            .OrderBy(x => x.Developer);

        // Purpose of loop: one summary line per developer.
        foreach (var t in totals)
            Console.WriteLine($"{t.Developer}: {t.Total}");

        Console.WriteLine($"json: {JsonSerializer.Serialize(contributions)}");

        Console.WriteLine();
    }

    #endregion
}
