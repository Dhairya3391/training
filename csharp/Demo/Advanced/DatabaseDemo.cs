// Module: database with C# demo
// Purpose: walk the full contribution CRUD cycle the portal needs
// Description: runs on a list shaped like the table, real MySQL code kept as reference
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// A contribution the portal stores. Property names match the contribution
/// table columns in project/schema.sql.
/// </summary>
public class DbContribution
{
    #region Public Properties

    public int Id { get; set; }

    public string Developer { get; set; } = string.Empty;

    public decimal Effort { get; set; }

    #endregion
}

/// <summary>
/// Runs the Database-with-C# demo and prints the result.
/// Real-life use: contribution CRUD against MySQL. The list below
/// stands in for the table so the demo runs without a live DB;
/// the real ADO.NET code is shown in RealCrudSql() as a comment.
/// </summary>
public static class DatabaseDemo
{
    #region Public Methods

    /// <summary>
    /// Create/Read/Update/Delete on an in-memory list shaped
    /// like the contribution table. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Database with C# (CRUD)");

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
    /// The same CRUD against a real MySQL database with ADO.NET.
    /// Not executed here (needs a live server) — reference only.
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
