using System.Data;

// Module: LINQ demo
// Purpose: total effort per developer, the heart of the appraisal report
// Description: GroupBy and Sum over a list, then the same filter idea over a DataTable
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Runs the LINQ demo and prints the result.
/// Real-life use: the quarterly appraisal report — total effort
/// per developer — is exactly a GroupBy + Sum.
/// </summary>
public static class LinqDemo
{
    #region Public Methods

    /// <summary>
    /// LINQ over a List, then the same idea over a
    /// DataTable. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("LINQ");

        // --- LINQ over a List ---
        var efforts = new List<(string Dev, decimal Effort)>
        {
            ("ajay", 4.5m), ("khushi", 3.0m), ("ajay", 1.5m),
        };

        var totals = efforts
            .GroupBy(e => e.Dev)
            .Select(g => $"{g.Key}: {g.Sum(e => e.Effort)}")
            .OrderBy(s => s);
        Console.WriteLine($"per developer: {string.Join(", ", totals)}");

        // --- LINQ over a DataTable ---
        var table = new DataTable();
        table.Columns.Add("developer", typeof(string));
        table.Columns.Add("effort", typeof(decimal));
        table.Rows.Add("ajay", 4.5m);
        table.Rows.Add("khushi", 3.0m);

        var devs = table.AsEnumerable()
            .Where(r => r.Field<decimal>("effort") >= 3.0m)
            .Select(r => r.Field<string>("developer"));
        Console.WriteLine($"effort >= 3: {string.Join(", ", devs)}");

        Console.WriteLine();
    }

    #endregion
}
