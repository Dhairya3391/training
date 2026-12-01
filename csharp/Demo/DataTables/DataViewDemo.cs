// Module: DataView demo
// Purpose: show sorting, filtering, searching, and UI projection over data
// Description: RowFilter expressions, multi-column Sort, binary search with
//   Find, ToTable distinct export, and two-way sync.
// Original Author: dhairya

using System.Data;

namespace AppraisalPortal.Training.DataTables;

/// <summary>
/// The view layer over the table above. Grids bind to this, not the raw
/// table — filtering and header-click sorting happen here without
/// re-querying MySQL. Took a bit to see DefaultView vs a new DataView are
/// just two lenses over the same rows.
/// </summary>
public static class DataViewDemo
{
    #region Public Methods

    /// <summary>
    /// Exercises filter, sort, Find, ToTable, and two-way sync. Called from
    /// Program.cs, once at startup.
    /// Process (7 steps): 1) borrow the sample table, 2) wrap it in a view,
    /// 3) RowFilter to Q1 high-effort rows, 4) clear + multi-column Sort,
    /// 5) binary Find on developer, 6) ToTable distinct + projection,
    /// 7) edit through the view to prove the table follows.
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

        // Purpose of loop: show each surviving row after the filter.
        foreach (DataRowView rowView in view)
        {
            Console.WriteLine($"  - {rowView["developer"]} ({rowView["effort"]}h, {rowView["type"]})");
        }

        // 4. Sort: multi-column sorting (e.g. effort DESC, developer ASC)
        // Real-life use: grid column header clicks sort the view without modifying table row order
        view.RowFilter = string.Empty; // clear filter
        view.Sort = "effort DESC, developer ASC";

        Console.WriteLine("sorted by effort DESC, developer ASC:");

        // Purpose of loop: show the new display order; table order is untouched.
        foreach (DataRowView rowView in view)
        {
            Console.WriteLine($"  - {rowView["developer"]}: {rowView["effort"]}h ({rowView["quarter"]})");
        }

        // 5. Fast binary searching with Find()
        // Requires the DataView to be sorted on the search key column(s)
        view.Sort = "developer";
        var searchDev = "khushi"; // string developer name to find, e.g. 'khushi'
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
