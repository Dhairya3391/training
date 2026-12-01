// Module: database with C# demo
// Purpose: walk the full contribution CRUD cycle the portal needs
// Description: runs on a list shaped like the table; real MySQL code kept
//   as reference in RealCrudSql.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Contribution row as the portal stores it. Names match the contribution
/// table columns in project/schema.sql on purpose, so the list below reads
/// like the real table.
/// </summary>
public class DbContribution
{
    #region Public Properties

    /// <summary>
    /// Row id. Possible values: any positive int, e.g. 1.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Who logged it. Possible values: a login name, e.g. 'ajay'.
    /// </summary>
    public string Developer { get; set; } = string.Empty;

    /// <summary>
    /// Hours logged. Possible values: any decimal >= 0, e.g. 4.5m.
    /// </summary>
    public decimal Effort { get; set; }

    #endregion
}

/// <summary>
/// CRUD without a live DB. I kept the "table" an in-memory list so the demo
/// runs offline; the genuine ADO.NET sits in RealCrudSql for reference.
/// </summary>
public static class DatabaseDemo
{
    #region Public Methods

    /// <summary>
    /// Create/Read/Update/Delete on a list shaped like contribution. Called
    /// from Program.cs, once at startup.
    /// Process (4 steps): insert khushi, update ajay's effort to 5.0,
    /// read it back, delete khushi — printing counts after each write.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Database with C# (CRUD)");

        // In-memory stand-in for the contribution table, 1 row to start.
        List<DbContribution> table =
        [
            new() { Id = 1, Developer = "ajay", Effort = 4.5m }
        ];

        // Full CRUD cycle on a list shaped like the contribution table.
        table.Add(new DbContribution { Id = 2, Developer = "khushi", Effort = 3.0m });
        Console.WriteLine($"rows after insert: {table.Count}");
        table.First(c => c.Id == 1).Effort = 5.0m;
        Console.WriteLine($"ajay effort after update: {table.First(c => c.Id == 1).Effort}");
        table.RemoveAll(c => c.Id == 2);
        Console.WriteLine($"rows after delete: {table.Count}");

        Console.WriteLine();
    }

    /// <summary>
    /// Same CRUD against real MySQL with ADO.NET. Reference only — never
    /// called, needs a live server. Kept here so the list demo above can
    /// be compared line for line with genuine SQL.
    /// <code>
    /// using var conn = new MySqlConnection("Server=localhost;Database=appraisal_portal;Uid=root;Pwd=...;");
    /// conn.Open();
    /// // Create:
    /// new MySqlCommand("INSERT INTO contribution (developerId, workType, effort, workDate, periodId) VALUES (3,'Development',4.5,'2026-05-12',1)", conn).ExecuteNonQuery();
    /// // Read:
    /// new MySqlCommand("SELECT id, developerId, effort FROM contribution", conn).ExecuteReader();
    /// // Update:
    /// new MySqlCommand("UPDATE contribution SET effort = 5.0 WHERE id = 1", conn).ExecuteNonQuery();
    /// // Delete:
    /// new MySqlCommand("DELETE FROM contribution WHERE id = 2", conn).ExecuteNonQuery();
    /// </code>
    /// </summary>
    public static void RealCrudSql() { }

    #endregion
}
