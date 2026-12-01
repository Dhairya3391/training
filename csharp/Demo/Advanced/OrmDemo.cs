// Module: ORM overview demo
// Purpose: show every ORM query shape without needing a live MySQL server.
// Description: a List stands in for the table; each block is labelled with
//   the real OrmLite / EF Core call it mirrors, including From-style
//   filtering (from ... where ... orderby ...). Runs fully offline.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// One contribution row. Overall tasks: carry the three columns the report
/// needs, with names matching the contribution table so the jump to real
/// SQL stays obvious. Example: Id 1, ajay, 4.5h.
/// </summary>
public class ContributionRow
{
    #region Public Properties

    /// <summary>Auto-increment PK stand-in. Example: 1.</summary>
    public int Id { get; set; }

    /// <summary>Who did the work. Possible values: ajay, khushi, mansi. Example: "ajay".</summary>
    public string Developer { get; set; } = string.Empty;

    /// <summary>Work bucket. Possible values: Development, Testing, Documentation. Example: "Development".</summary>
    public string WorkType { get; set; } = string.Empty;

    /// <summary>Hours logged. Must be &gt; 0. Example: 4.5m.</summary>
    public decimal Effort { get; set; }

    #endregion
}

/// <summary>
/// Overall tasks: walk the full ORM surface (insert, filter, sort, page,
/// aggregate, update, delete, transactions) against the in-memory table and
/// print each step. Real-life use: this is the exact call sequence the
/// portal's ContributionService runs, just pointed at MySQL for real.
/// </summary>
public static class OrmDemo
{
    #region Public Methods

    /// <summary>
    /// Tasks: seed list, then mirror each ORM call in order.
    /// Called From: Program.cs, once at startup.
    /// Process logic: create -&gt; read (all / filtered / single) -&gt; sort + page
    /// -&gt; aggregates -&gt; update -&gt; delete -&gt; transaction demo.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("ORM (overview)");

        // Standing in for the contribution table. Next id logic below mimics
        // AUTO_INCREMENT: real OrmLite returns it via Insert(selectIdentity: true).
        var table = new List<ContributionRow>
        {
            new() { Id = 1, Developer = "ajay", WorkType = "Development", Effort = 4.5m },
            new() { Id = 2, Developer = "khushi", WorkType = "Testing", Effort = 3.0m },
            new() { Id = 3, Developer = "mansi", WorkType = "Development", Effort = 5.0m },
        };
        int NextId() => table.Count == 0 ? 1 : table.Max(c => c.Id) + 1;

        // --- 1. Insert. Real call: db.Insert(row, selectIdentity: true) ---
        var sneha = new ContributionRow { Id = NextId(), Developer = "sneha", WorkType = "Testing", Effort = 2.0m };
        table.Add(sneha);
        Console.WriteLine($"insert: sneha got id {sneha.Id}, rows now {table.Count}");

        // --- 2. Select all. Real call: db.Select<ContributionRow>() ---
        var all = table.ToList();
        Console.WriteLine($"select all: {all.Count} rows");

        // --- 3. Filtering with from + where (the From<T> analogue) ---
        // Real OrmLite: db.Select(db.From<ContributionRow>().Where(c => ...)).
        // In-memory that is exactly "from ... where ... select", so I write it
        // that way here to keep the mapping one-to-one.
        var seniors =
            from c in table
            where c.Developer == "ajay" || c.Developer == "mansi"
            select c;
        Console.WriteLine($"from+where seniors: {string.Join(", ", seniors.Select(c => c.Developer))}");

        // Method twin. Real call: db.Select<ContributionRow>(c => c.Effort >= 3).
        var big = table.Where(c => c.Effort >= 3.0m).ToList();
        Console.WriteLine($"where effort >= 3: {big.Count} rows");

        // AND + OR combo, the bread-and-butter report filter.
        // Real call: db.From<T>().Where(c => c.WorkType == "Development").And(c => c.Effort >= 4).
        var devAndBig =
            from c in table
            where c.WorkType == "Development" && c.Effort >= 4.0m
            select c.Developer;
        Console.WriteLine($"dev AND big: {string.Join(", ", devAndBig)}");

        // IN-list filter. Real call: ...Where(c => Sql.In(c.Developer, "ajay", "khushi")).
        var team = new[] { "ajay", "khushi" };
        var inTeam = table.Where(c => team.Contains(c.Developer)).ToList();
        Console.WriteLine($"IN (ajay, khushi): {inTeam.Count} rows");

        // --- 4. from + where + orderby + limit (paging) ---
        // Real call: db.Select(db.From<T>().Where(...).OrderByDescending(c => c.Effort).Limit(skip, take)).
        var topPage =
            (from c in table
             where c.Effort >= 2.0m
             orderby c.Effort descending
             select c).Skip(0).Take(2).ToList();
        Console.WriteLine($"top 2 by effort: {string.Join(", ", topPage.Select(c => $"{c.Developer}:{c.Effort:F2}"))}");

        // --- 5. Single-row reads ---
        // Real calls: db.SingleById<T>(id), db.Single<T>(predicate), First equivalents.
        var byId = table.Single(c => c.Id == 1); // SingleById(1)
        var onlyMansi = table.Single(c => c.Developer == "mansi"); // Single(predicate)
        var missing = table.SingleOrDefault(c => c.Id == 999); // null, no throw
        Console.WriteLine($"single id 1 is {byId.Developer}, mansi effort {onlyMansi.Effort:F2}, missing null? {missing == null}");

        // --- 6. Existence + counts. Real: db.Exists(...), db.Count(...), db.Scalar ---
        bool anyDocs = table.Any(c => c.WorkType == "Documentation");
        int devCount = table.Count(c => c.WorkType == "Development");
        decimal totalEffort = table.Sum(c => c.Effort); // real: db.SqlScalar<decimal>("SELECT SUM(effort) ...")
        Console.WriteLine($"any docs {anyDocs}, dev rows {devCount}, total {totalEffort:F2}h");

        // GroupBy report - what the appraisal totals query becomes in SQL.
        var totals = table
            .GroupBy(c => c.Developer)
            .OrderBy(g => g.Key)
            .Select(g => $"{g.Key}: {g.Sum(x => x.Effort):F2}h");
        Console.WriteLine($"per developer: {string.Join(", ", totals)}");

        // --- 7. Update. Real calls: db.Update(row), db.UpdateOnly(() => new T { Effort = x }, where) ---
        byId.Effort = 5.0m;
        Console.WriteLine($"update: ajay effort now {table.Single(c => c.Id == 1).Effort:F2}");

        // UpdateOnly analogue: touch one column on matching rows, leave rest alone.
        foreach (var c in table.Where(c => c.Developer == "khushi"))
        {
            c.Effort += 0.5m;
        }
        Console.WriteLine($"update-only: khushi now {table.First(c => c.Developer == "khushi").Effort:F2}");

        // --- 8. Delete. Real: db.DeleteById<T>(id), db.Delete<T>(where) ---
        table.RemoveAll(c => c.Id == sneha.Id);
        Console.WriteLine($"delete sneha, rows left {table.Count}");

        // --- 9. Transaction: commit path ---
        // Real: using (var tx = db.OpenTransaction()) { ...; tx.Commit(); }
        // I snapshot and restore on failure to mimic rollback below.
        var backup = table.Select(c => new ContributionRow
        {
            Id = c.Id, Developer = c.Developer, WorkType = c.WorkType, Effort = c.Effort,
        }).ToList();
        try
        {
            table.Add(new ContributionRow { Id = NextId(), Developer = "dhruvil", WorkType = "Testing", Effort = 1.5m });
            // commit point: nothing to do in-memory, rows just stay.
            Console.WriteLine($"tx commit: added dhruvil, rows now {table.Count}");
        }
        catch
        {
            table = backup;
            throw;
        }

        // --- 10. Transaction: rollback path ---
        try
        {
            table.Add(new ContributionRow { Id = NextId(), Developer = "temp", WorkType = "Other", Effort = 9.9m });
            throw new Exception("boom"); // something failed mid-batch
        }
        catch
        {
            table = backup.Concat(table.Where(c => c.Developer == "dhruvil")).ToList();
            // temp row never survived - same as a rolled-back INSERT.
        }
        Console.WriteLine($"tx rollback: temp gone? {!table.Any(c => c.Developer == "temp")}, rows {table.Count}");

        Console.WriteLine("EF Core / Dapper / OrmLite do this mapping against MySQL for real.");
        Console.WriteLine();
    }

    #endregion
}
