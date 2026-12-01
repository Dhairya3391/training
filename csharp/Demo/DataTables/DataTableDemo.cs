// Module: DataTable demo
// Purpose: build and manage an in-memory contributions table with schema,
//   CRUD, and change tracking
// Description: schema definition, PrimaryKey, AutoIncrement, Select queries,
//   RowState lifecycle, and AcceptChanges.
// Original Author: dhairya

using System.Data;

namespace AppraisalPortal.Training.DataTables;

/// <summary>
/// In-memory contributions grid. I kept this around because the portal's
/// grid can bind straight to a DataTable when rows come back from MySQL
/// via a DataAdapter — same shape, plus free change tracking.
/// </summary>
public static class DataTableDemo
{
    #region Public Methods

    /// <summary>
    /// Builds the shared sample table other demos reuse. Called from
    /// DataViewDemo.Run and usable anywhere a small contribution set helps.
    /// Process: defines id/developer/quarter/effort/type columns with a PK,
    /// loads five rows, then commits so every row starts Unchanged.
    /// </summary>
    /// <returns>DataTable named 'contribution' with 5 committed rows.
    /// Columns: id (int, auto-increment PK), developer (string,
    /// e.g. 'ajay'), quarter (string, e.g. 'Q1 FY27'), effort (decimal,
    /// e.g. 4.5m), type (string, e.g. 'feature').</returns>
    public static DataTable CreateSampleTable()
    {
        var table = new DataTable("contribution");

        // Primary key column with AutoIncrement
        var idColumn = new DataColumn("id", typeof(int))
        {
            AutoIncrement = true,
            AutoIncrementSeed = 1,
            AutoIncrementStep = 1,
            AllowDBNull = false,
            Unique = true
        };
        table.Columns.Add(idColumn);

        // Core business columns
        table.Columns.Add(new DataColumn("developer", typeof(string)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("quarter", typeof(string)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("effort", typeof(decimal)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("type", typeof(string)) { AllowDBNull = false });

        // Set PrimaryKey constraint (enables fast Rows.Find)
        table.PrimaryKey = [idColumn];

        // Populate sample rows
        table.Rows.Add(null, "ajay", "Q1 FY27", 4.5m, "feature");
        table.Rows.Add(null, "khushi", "Q1 FY27", 3.0m, "bugfix");
        table.Rows.Add(null, "priya", "Q1 FY27", 2.5m, "refactor");
        table.Rows.Add(null, "ajay", "Q2 FY27", 1.5m, "feature");
        table.Rows.Add(null, "hardd", "Q1 FY27", 5.0m, "review");

        // Commit initial load so all rows start with DataRowState.Unchanged
        table.AcceptChanges();

        return table;
    }

    /// <summary>
    /// Walks schema, row ops, PK lookup, Select filtering, and the RowState
    /// lifecycle. Called from Program.cs, once at startup.
    /// Process (6 steps): 1) schema + auto-increment, 2) add rows two ways,
    /// 3) Find by PK, 4) Select with filter + sort, 5) Added-Unchanged-
    /// Modified-Deleted cycle, 6) Delete vs Remove cleanup.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("DataTable");

        // 1. Schema setup & auto-increment
        var table = new DataTable("contribution");
        var idCol = table.Columns.Add("id", typeof(int));
        idCol.AutoIncrement = true;
        idCol.AutoIncrementSeed = 1;
        idCol.AutoIncrementStep = 1;
        table.PrimaryKey = [idCol];

        table.Columns.Add("developer", typeof(string));
        table.Columns.Add("quarter", typeof(string));
        table.Columns.Add("effort", typeof(decimal));
        // this is other way to add constraints without creating column object explicitly.
        // DataColumn DcID = table.Columns.Add("effort", typeof(decimal));
        // DcID.AllowDBNull = true;

        // 2. Adding rows (Rows.Add and NewRow)
        table.Rows.Add(null, "ajay", "Q1 FY27", 4.5m);
        table.Rows.Add(null, "khushi", "Q1 FY27", 3.0m);

        var customRow = table.NewRow();
        customRow["developer"] = "priya";
        customRow["quarter"] = "Q1 FY27";
        customRow["effort"] = 2.5m;
        table.Rows.Add(customRow);

        Console.WriteLine($"table schema: {table.TableName} ({table.Columns.Count} cols, PK: {table.PrimaryKey[0].ColumnName})");
        Console.WriteLine($"total rows loaded: {table.Rows.Count}");

        // 3. Fast lookup using PrimaryKey: Rows.Find(key)
        var foundRow = table.Rows.Find(2);
        Console.WriteLine($"lookup by PK (id = 2): {foundRow?["developer"]} ({foundRow?["effort"]}h)");

        // 4. Filtering with DataTable.Select (expression + sort)
        var highEffortRows = table.Select("effort >= 3.0", "effort DESC");
        var formattedSelect = string.Join(", ", highEffortRows.Select(r => $"{r["developer"]} ({r["effort"]}h)"));
        Console.WriteLine($"filtered via Select('effort >= 3.0'): {formattedSelect}");

        // 5. RowState lifecycle and change tracking (viva topic: Added -> Unchanged -> Modified -> Deleted)
        var trackerRow = table.NewRow();
        trackerRow["developer"] = "suresh";
        trackerRow["quarter"] = "Q1 FY27";
        trackerRow["effort"] = 1.0m;
        Console.WriteLine($"row state before adding: {trackerRow.RowState}"); // Detached

        table.Rows.Add(trackerRow);
        Console.WriteLine($"row state after Rows.Add: {trackerRow.RowState}"); // Added

        table.AcceptChanges();
        Console.WriteLine($"row state after AcceptChanges: {trackerRow.RowState}"); // Unchanged

        trackerRow["effort"] = 2.0m;
        Console.WriteLine($"row state after modification: {trackerRow.RowState}"); // Modified

        // 6. Delete() vs Remove():
        // Delete() sets RowState to Deleted so the DataAdapter knows to issue a SQL DELETE statement.
        // table.Rows.Remove() immediately purges the row from memory without leaving a delete record.
        trackerRow.Delete();
        Console.WriteLine($"row state after Delete(): {trackerRow.RowState}"); // Deleted

        table.AcceptChanges(); // permanently removes deleted row from collection
        Console.WriteLine($"rows remaining after final AcceptChanges: {table.Rows.Count}");

        Console.WriteLine();
    }

    #endregion
}
