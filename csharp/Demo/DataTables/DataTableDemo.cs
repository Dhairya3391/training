// Module: DataTable demo
// Purpose: build an in-memory contributions table the grid could bind to
// Description: two columns, two rows, then one cell read back
// Author: dhairya

using System.Data;

namespace AppraisalPortal.Training.DataTables;

/// <summary>
/// Runs the DataTable demo and prints the result to the console.
/// Real-life use: the contributions grid in the portal can bind
/// straight to a DataTable when data comes back from MySQL.
/// </summary>
public static class DataTableDemo
{
    #region Public Methods

    /// <summary>
    /// Builds a small contributions table in memory, adds two
    /// rows, then reads one cell back. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("DataTable");

        var table = new DataTable("contribution");
        table.Columns.Add("developer", typeof(string));
        table.Columns.Add("effort", typeof(decimal));

        table.Rows.Add("ajay", 4.5m);
        table.Rows.Add("khushi", 3.0m);

        Console.WriteLine($"rows: {table.Rows.Count}");
        Console.WriteLine($"first developer: {table.Rows[0]["developer"]}");

        Console.WriteLine();
    }

    #endregion
}
