// Module: DataView demo
// Purpose: show sorting, filtering, searching, and UI projection over a DataTable
// Description: RowFilter expressions, multi-column Sort, binary search with Find, ToTable distinct export, and two-way sync
// Author: dhairya

using System.Data;

namespace AppraisalPortal.Training.DataTables;

/// <summary>
/// Runs the DataView demo and prints the result to the console.
/// Real-life use: UI grids in desktop/web forms bind directly to a
/// DataView (or table.DefaultView) to support instant client-side
/// filtering, header-click sorting, and distinct dropdowns without
/// re-querying MySQL.
/// </summary>
public static class DataViewDemo
{
    #region Public Methods

    /// <summary>
    /// Demonstrates RowFilter, Sort, Find, RowStateFilter, ToTable projections,
    /// and two-way data synchronization. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("DataView");

        // 1. Obtain a populated DataTable from DataTableDemo
        var table = DataTableDemo.CreateSampleTable();

        // 2. DefaultView vs custom DataView
        // table.DefaultView is built-in; new DataView(table) creates an independent view
        var view = new DataView(table);
        Console.WriteLine($"underlying table rows: {table.Rows.Count}, view rows: {view.Count}");

        // 3. RowFilter: dynamic SQL-like filtering expression
        // Real-life use: filter the contributions grid by quarter and high effort
        view.RowFilter = "quarter = 'Q1 FY27' AND effort >= 3.0";
        Console.WriteLine($"filtered (quarter = 'Q1 FY27' AND effort >= 3.0): {view.Count} rows");
        foreach (DataRowView rowView in view)
        {
            Console.WriteLine($"  - {rowView["developer"]} ({rowView["effort"]}h, {rowView["type"]})");
        }

        // 4. Sort: multi-column sorting (e.g. effort DESC, developer ASC)
        // Real-life use: grid column header clicks sort the view without modifying table row order
        view.RowFilter = string.Empty; // clear filter
        view.Sort = "effort DESC, developer ASC";

        Console.WriteLine("sorted by effort DESC, developer ASC:");
        foreach (DataRowView rowView in view)
        {
            Console.WriteLine($"  - {rowView["developer"]}: {rowView["effort"]}h ({rowView["quarter"]})");
        }
        

        // 5. Fast binary searching with Find()
        // Requires the DataView to be sorted on the search key column(s)
        view.Sort = "developer";
        var searchDev = "khushi";
        var foundIndex = view.Find(searchDev);
        if (foundIndex != -1)
        {
            var foundRow = view[foundIndex];
            Console.WriteLine($"binary search (Find '{searchDev}'): index {foundIndex} -> {foundRow["developer"]} ({foundRow["effort"]}h)");
        }

        // 6. Projections and distinct values via ToTable()
        // ToTable(tableName, isDistinct, columnNames...)
        // Real-life use: populate a developer dropdown list with distinct names from the contributions table
        var distinctDevsTable = view.ToTable("DistinctDevelopers", distinct: true, "developer");
        var devList = distinctDevsTable.AsEnumerable().Select(r => r.Field<string>("developer"));
        Console.WriteLine($"distinct developers via ToTable(): {string.Join(", ", devList)}");

        // Subset projection table with selected columns
        var summaryTable = view.ToTable("EffortSummary", false, "developer", "quarter", "effort");
        Console.WriteLine($"projected summary table cols: {string.Join(", ", summaryTable.Columns.Cast<DataColumn>().Select(c => c.ColumnName))}");

        // 7. Two-way data synchronization
        // Editing data via DataRowView immediately reflects in the underlying DataTable,
        // and edits in DataTable immediately reflect in any active DataView.
        view.RowFilter = "developer = 'khushi'";
        if (view.Count > 0)
        {
            var khushiView = view[0];
            Console.WriteLine($"khushi effort before view edit: {khushiView["effort"]}h");

            // Edit through the DataRowView
            khushiView["effort"] = 3.5m;

            // Check the underlying DataTable to prove synchronization
            var rawRow = table.Rows.Find(2); // khushi's id is 2
            Console.WriteLine($"khushi effort in underlying DataTable after view edit: {rawRow?["effort"]}h");
            Console.WriteLine($"row state in underlying DataTable: {rawRow?.RowState}"); // Modified
        }

        Console.WriteLine();
    }

    #endregion
}
