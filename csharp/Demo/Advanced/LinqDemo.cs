using System.Data;

// Module: LINQ demo
// Purpose: the appraisal report in one place - filtering, grouping and shaping
//   contribution rows with both LINQ spellings (query + method).
// Description: runs on a small in-memory list shaped like the contribution
//   table, then repeats the same ideas over a DataTable via AsEnumerable().
//   I kept the data tiny on purpose so every printout is easy to eyeball.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Overall tasks: show both LINQ spellings over the same data and print
/// each result, so the report queries later feel familiar.
/// Real-life use: quarterly totals per developer, the team grid filter,
/// and the "effort &gt;= 3" shortlist are all just these calls.
/// </summary>
public static class LinqDemo
{
    #region Public Methods

    /// <summary>
    /// Tasks: run every LINQ shape once (filter, sort, group, join, page,
    /// aggregate) in query + method syntax, then the DataTable version.
    /// Called From: Program.cs, once at startup.
    /// Process logic: build list -&gt; filter -&gt; shape -&gt; print; same order
    /// for the DataTable half so the two stay comparable.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("LINQ");

        // Small table stand-in. Fields mirror contribution columns so the
        // queries below read like the real report ones.
        // WorkType values: Development, Testing, Documentation (see seed).
        var contributions = new List<ContributionSample>
        {
            new("ajay", "Development", 4.5m, new DateTime(2026, 5, 12)),
            new("ajay", "Documentation", 1.5m, new DateTime(2026, 5, 20)),
            new("khushi", "Testing", 3.0m, new DateTime(2026, 5, 14)),
            new("mansi", "Development", 5.0m, new DateTime(2026, 6, 2)),
            new("khushi", "Development", 2.0m, new DateTime(2026, 6, 25)),
        };

        // --- 1. Filtering with from + where (query syntax) ---
        // This is the spelling the training sheet means by "filtering with
        // from": from names each row, where keeps the ones we want.
        var bigEfforts =
            from c in contributions
            where c.Effort >= 3.0m
            select $"{c.Developer} {c.Effort:F2}h";
        Console.WriteLine($"effort >= 3: {string.Join(", ", bigEfforts)}");

        // Same filter, method spelling. I tend to reach for this one for
        // single-condition filters - less ceremony.
        var bigEffortsMethod = contributions
            .Where(c => c.Effort >= 3.0m)
            .Select(c => $"{c.Developer} {c.Effort:F2}h");
        Console.WriteLine($"same via Where(): {string.Join(", ", bigEffortsMethod)}");

        // --- 2. from + where + orderby ---
        // orderby here is Effort descending, so the hardest-working row prints first.
        var ordered =
            from c in contributions
            where c.WorkType == "Development"
            orderby c.Effort descending
            select $"{c.Developer}:{c.Effort:F2}";
        Console.WriteLine($"dev work, biggest first: {string.Join(", ", ordered)}");

        // Method twin: OrderByDescending + ThenBy for tie-breaks.
        var orderedMethod = contributions
            .Where(c => c.WorkType == "Development")
            .OrderByDescending(c => c.Effort)
            .ThenBy(c => c.Developer)
            .Select(c => $"{c.Developer}:{c.Effort:F2}");
        Console.WriteLine($"same via OrderByDescending: {string.Join(", ", orderedMethod)}");

        // --- 3. let: name an intermediate so the select stays readable ---
        // Quarter math: month 4-6 is Q1 here (Apr-Jun window). Worked example:
        // 2026-05-12 -> month 5 -> Q1.
        var withQuarter =
            from c in contributions
            let quarter = c.WorkDate.Month <= 6 ? "Q1" : "Q2"
            where quarter == "Q1"
            select $"{c.Developer} in {quarter}";
        Console.WriteLine($"Q1 rows: {string.Join(", ", withQuarter)}");

        // --- 4. GroupBy + Sum: the actual appraisal total ---
        // Query spelling needs "group ... by ... into" to keep grouping.
        var totalsQuery =
            from c in contributions
            group c by c.Developer into g
            orderby g.Key
            select $"{g.Key}: {g.Sum(x => x.Effort):F2}h";
        Console.WriteLine($"per developer: {string.Join(", ", totalsQuery)}");

        // Per developer per work type - two keys, shows grouping depth.
        var totalsByType = contributions
            .GroupBy(c => new { c.Developer, c.WorkType })
            .OrderBy(g => g.Key.Developer)
            .ThenBy(g => g.Key.WorkType)
            .Select(g => $"{g.Key.Developer}/{g.Key.WorkType}: {g.Sum(x => x.Effort):F2}h");
        Console.WriteLine($"per dev per type: {string.Join("; ", totalsByType)}");

        // --- 5. Join: contributions x developers (org chart lookup) ---
        var developers = new List<(string Name, string Role)>
        {
            ("ajay", "SrDeveloper"), ("khushi", "JrDeveloper"), ("mansi", "SrDeveloper"),
        };

        // Query join reads almost like SQL here.
        var withRoles =
            from c in contributions
            join d in developers on c.Developer equals d.Name
            where d.Role == "SrDeveloper"
            select $"{c.Developer} ({d.Role}) {c.Effort:F2}h";
        Console.WriteLine($"senior rows: {string.Join(", ", withRoles)}");

        // Left outer join via GroupJoin: keeps devs with zero rows too.
        // DefaultIfEmpty is the trick - without it missing devs just vanish.
        var roster = new[] { "ajay", "khushi", "sneha" }; // sneha has no rows yet
        var leftJoin =
            from name in roster
            join c in contributions on name equals c.Developer into rows
            from r in rows.DefaultIfEmpty()
            select $"{name}: {(r == null ? 0 : r.Effort):F2}h";
        Console.WriteLine($"everyone incl. empty: {string.Join(", ", leftJoin)}");

        // --- 6. Flattening with two froms (= SelectMany) ---
        // Each developer holds an evidence list; two froms flatten to one stream.
        var evidence = new List<(string Dev, List<string> Links)>
        {
            ("ajay", ["link-a1", "link-a2"]), ("khushi", ["link-k1"]),
        };
        var flat =
            from e in evidence
            from link in e.Links
            select $"{e.Dev}->{link}";
        Console.WriteLine($"flattened links: {string.Join(", ", flat)}");

        // --- 7. Existence + quantifiers: Any / All / Contains ---
        // Any short-circuits on first match, so this stays cheap on big lists.
        bool hasDocs = contributions.Any(c => c.WorkType == "Documentation");
        bool allPositive = contributions.All(c => c.Effort > 0);
        bool hasAjay = contributions.Select(c => c.Developer).Contains("ajay");
        Console.WriteLine($"has docs {hasDocs}, all positive {allPositive}, ajay present {hasAjay}");

        // --- 8. Picking one row: First / Single + OrDefault friends ---
        // First = "give me the top one"; Single = "there must be exactly one".
        // The OrDefault variants return null instead of throwing when empty.
        var firstBig = contributions
            .OrderByDescending(c => c.Effort)
            .First();
        var maybeMissing = contributions
            .Where(c => c.Developer == "nobody")
            .FirstOrDefault();
        Console.WriteLine($"top effort by {firstBig.Developer}, missing lookup null? {maybeMissing == null}");

        // --- 9. Paging: Skip + Take (page 1, size 2) ---
        // Page math: page 2 of size 2 skips (2-1)*2 = 2 rows. Classic grid paging.
        int page = 1, pageSize = 2;
        var pageRows = contributions
            .OrderBy(c => c.Developer)
            .ThenBy(c => c.WorkDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => c.Developer);
        Console.WriteLine($"page {page}: {string.Join(", ", pageRows)}");

        // --- 10. Aggregates + Distinct + ToDictionary / ToLookup ---
        var efforts = contributions.Select(c => c.Effort);
        Console.WriteLine($"count {contributions.Count}, sum {efforts.Sum():F2}, "
            + $"avg {efforts.Average():F2}, min {efforts.Min():F2}, max {efforts.Max():F2}");

        var types = contributions.Select(c => c.WorkType).Distinct().OrderBy(t => t);
        Console.WriteLine($"work types: {string.Join(", ", types)}");

        // Dictionary for id-style lookup, Lookup for one-to-many grouping.
        var byDev = contributions.ToLookup(c => c.Developer);
        Console.WriteLine($"ajay rows via lookup: {byDev["ajay"].Count()}");

        // --- 11. Same filter idea over a DataTable (grid backing store) ---
        var table = new DataTable();
        table.Columns.Add("developer", typeof(string));
        table.Columns.Add("workType", typeof(string));
        table.Columns.Add("effort", typeof(decimal));
        foreach (var c in contributions)
        {
            table.Rows.Add(c.Developer, c.WorkType, c.Effort);
        }

        // AsEnumerable lets LINQ see DataRows; Field<T> is the typed accessor.
        var tableQuery =
            from r in table.AsEnumerable()
            where r.Field<decimal>("effort") >= 3.0m
            orderby r.Field<decimal>("effort") descending
            select $"{r.Field<string>("developer")}:{r.Field<decimal>("effort"):F2}";
        Console.WriteLine($"table, effort >= 3: {string.Join(", ", tableQuery)}");

        // GroupBy over the table - same report total, different source.
        var tableTotals = table.AsEnumerable()
            .GroupBy(r => r.Field<string>("developer"))
            .OrderBy(g => g.Key)
            .Select(g => $"{g.Key}: {g.Sum(r => r.Field<decimal>("effort")):F2}h");
        Console.WriteLine($"table totals: {string.Join(", ", tableTotals)}");

        Console.WriteLine();
    }

    #endregion

    #region Private Members

    // Tiny row shape so the demo reads without dragging in the full model.
    // Developer values: ajay, khushi, mansi. Effort is hours, DECIMAL(5,2).
    private sealed record ContributionSample(
        string Developer,
        string WorkType,
        decimal Effort,
        DateTime WorkDate);

    #endregion
}
