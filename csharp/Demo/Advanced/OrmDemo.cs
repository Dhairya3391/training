// Module: ORM overview demo
// Purpose: show what an ORM query feels like without needing a live database
// Description: a list stands in for the table, the Where reads like EF Core
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// What an ORM (EF Core / Dapper) does for us vs plain ADO.NET:
/// maps a DB row to this object automatically, so we stop writing
/// "reader.GetString(0)" by hand. This demo uses an in-memory list
/// standing in for the table — same shape, no live DB needed.
/// Property names match the contribution table columns.
/// </summary>
public class ContributionRow
{
    #region Public Properties

    public int Id { get; set; }

    public string Developer { get; set; } = string.Empty;

    public decimal Effort { get; set; }

    #endregion
}

/// <summary>
/// Runs the ORM-overview demo and prints the result.
/// </summary>
public static class OrmDemo
{
    #region Public Methods

    /// <summary>
    /// Mimics what "db.Contributions.Where(...)" returns
    /// with EF Core - here the "table" is just a list. Called once
    /// from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("ORM (overview)");

        // Standing in for the contribution table.
        var table = new List<ContributionRow>
        {
            new() { Id = 1, Developer = "ajay", Effort = 4.5m },
            new() { Id = 2, Developer = "khushi", Effort = 3.0m }
        };

        // With a real ORM this would be:
        //   db.Contributions.Where(c => c.Developer == "ajay").ToList();
        var ajays = table.Where(c => c.Developer == "ajay").ToList();
        Console.WriteLine($"ajay rows: {ajays.Count}, effort: {ajays.Sum(c => c.Effort)}");
        Console.WriteLine("EF Core / Dapper do this mapping against MySQL for real.");

        Console.WriteLine();
    }

    #endregion
}
