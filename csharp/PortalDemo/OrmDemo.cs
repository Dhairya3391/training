// Module: OrmLite feature demo
// Purpose: every OrmLite query shape in one runnable pass, portal-flavoured.
// Description: builds a small employee table, then walks schema, CRUD,
//   From-based filtering/sorting/paging, scalars, raw SQL and both
//   transaction paths. Needs MySQL (same connection default as elsewhere).
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using ServiceStack.DataAnnotations;
using ServiceStack.Data;
using System.Data;

/// <summary>
/// Overall tasks: prove each OrmLite call against a scratch table and print
/// what came back, so services later just reuse these shapes.
/// Called From: Program.cs menu (option 1 / Run all).
/// Process logic: fresh schema -> seed -> reads -> From filters -> write
/// ops -> raw SQL -> commit tx -> rollback tx.
/// </summary>
public static class OrmDemo
{
    #region Public Methods

    /// <summary>
    /// Tasks: run the whole OrmLite surface once, printing each result.
    /// Called From: Program.cs menu.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("showing what ormlite does");

        var factory = new OrmLiteConnectionFactory(ConnectionString, MySqlDialect.Provider);

        using (var db = factory.OpenDbConnection())
        {
            // Fresh scratch table so re-runs never see yesterday's rows.
            db.DropAndCreateTable<OrmEmployee>();
            Console.WriteLine("made OrmEmployee table fresh");

            // Seed: Insert returns the AUTO_INCREMENT id when asked.
            var e1 = new OrmEmployee { Name = "ajay", Email = "ajay@mail.com", Role = "SrDeveloper" };
            var e2 = new OrmEmployee { Name = "khushi", Email = "khushi@mail.com", Role = "JrDeveloper" };
            var e3 = new OrmEmployee { Name = "mansi", Email = "mansi@mail.com", Role = "SrDeveloper", ManagerId = null };
            e1.Id = (int)db.Insert(e1, selectIdentity: true);
            e2.Id = (int)db.Insert(e2, selectIdentity: true);
            e3.Id = (int)db.Insert(e3, selectIdentity: true);
            // ajay mentors khushi - gives the manager-filter demo something to find.
            e2.ManagerId = e1.Id;
            db.Update(e2);
            Console.WriteLine($"added ajay ({e1.Id}), khushi ({e2.Id}), mansi ({e3.Id})");

            // Select all - the plain "give me everything" read.
            var all = db.Select<OrmEmployee>();
            Console.WriteLine($"total rows now {all.Count}");

            // Inline predicate - fine for one-off filters.
            var srs = db.Select<OrmEmployee>(e => e.Role == "SrDeveloper");
            Console.WriteLine($"found {srs.Count} senior developers");

            // --- Filtering with From: the composable query builder ---
            // From<T>() builds a SqlExpression you keep refining before it ever
            // hits the server. This is the shape services should prefer once a
            // filter has more than one condition.

            // from + where (single condition).
            var qSenior = db.From<OrmEmployee>().Where(e => e.Role == "SrDeveloper");
            Console.WriteLine($"From+Where seniors: {db.Select(qSenior).Count}");

            // from + where + AND. Finds senior devs named like 'a%' - both must hold.
            var qAnd = db.From<OrmEmployee>()
                .Where(e => e.Role == "SrDeveloper")
                .And(e => e.Name.StartsWith("a")); // StartsWith becomes LIKE 'a%' in SQL
            Console.WriteLine($"From Where+And: {string.Join(", ", db.Select(qAnd).Select(e => e.Name))}");

            // from + where + OR. Either branch matching is enough.
            var qOr = db.From<OrmEmployee>()
                .Where(e => e.Role == "TeamLead")
                .Or(e => e.Name == "khushi");
            Console.WriteLine($"From Where+Or: {string.Join(", ", db.Select(qOr).Select(e => e.Name))}");

            // from + IN list. Handy for "anyone on this team" filters.
            var team = new[] { "ajay", "khushi" };
            var qIn = db.From<OrmEmployee>().Where(e => Sql.In(e.Name, team));
            Console.WriteLine($"From IN team: {db.Select(qIn).Count} rows");

            // from + where + orderby. Biggest names first here just to show sorting.
            var qOrdered = db.From<OrmEmployee>()
                .Where(e => e.Id > 0)
                .OrderByDescending(e => e.Name);
            Console.WriteLine($"From OrderByDesc: {string.Join(", ", db.Select(qOrdered).Select(e => e.Name))}");

            // from + where + orderby + limit = paging.
            // Page math: page 1 size 2 -> Limit(skip 0, take 2).
            int page = 1, pageSize = 2;
            var qPage = db.From<OrmEmployee>()
                .OrderBy(e => e.Id)
                .Limit((page - 1) * pageSize, pageSize);
            var pageRows = db.Select(qPage);
            Console.WriteLine($"From Limit page {page}: {string.Join(", ", pageRows.Select(e => e.Name))}");

            // Same builder drives Single / Count / Exists without new SQL strings.
            var oneSenior = db.Single(db.From<OrmEmployee>()
                .Where(e => e.Role == "SrDeveloper")
                .OrderBy(e => e.Id)
                .Limit(1));
            Console.WriteLine($"From Single: first senior is {oneSenior.Name}");

            long seniorCount = db.Count(db.From<OrmEmployee>().Where(e => e.Role == "SrDeveloper"));
            bool anyLead = db.Exists(db.From<OrmEmployee>().Where(e => e.Role == "TeamLead"));
            Console.WriteLine($"From Count seniors {seniorCount}, any lead {anyLead}");

            // SingleById - primary-key lookup, the fastest read here.
            OrmEmployee one = db.SingleById<OrmEmployee>(e1.Id);
            Console.WriteLine($"looked up id {e1.Id} and got {one.Name}");

            // Update full row, then UpdateOnly for one column.
            one.Role = "TeamLead";
            db.Update(one);
            Console.WriteLine($"changed ajay role to {db.SingleById<OrmEmployee>(e1.Id).Role}");

            // UpdateOnly touches Effort... here Role - without loading the row first.
            db.UpdateOnly(() => new OrmEmployee { Role = "SrDeveloper" },
                where: e => e.Name == "khushi");
            Console.WriteLine($"update-only: khushi now {db.SingleById<OrmEmployee>(e2.Id).Role}");

            // Delete one id, then Delete with a predicate (bulk).
            db.DeleteById<OrmEmployee>(e3.Id);
            Console.WriteLine($"deleted mansi, rows left {db.Select<OrmEmployee>().Count}");

            // Scalar + raw SQL escapes for things the builder cannot say nicely.
            var count = db.Scalar<long>(db.From<OrmEmployee>().Select(Sql.Count("*")));
            Console.WriteLine($"count via From Scalar gives {count}");

            var rawCount = db.SqlScalar<int>("SELECT COUNT(id) FROM OrmEmployee");
            Console.WriteLine($"count with raw sql gives {rawCount}");

            var rows = db.SqlList<Dictionary<string, object>>("SELECT name, role FROM OrmEmployee ORDER BY name");
            foreach (var r in rows)
            {
                Console.WriteLine($"{r["name"]} works as {r["role"]}");
            }

            // Save = upsert: inserts when pk is 0, updates otherwise.
            var sneha = new OrmEmployee { Name = "sneha", Email = "sneha@mail.com", Role = "JrDeveloper" };
            db.Save(sneha);
            sneha.Role = "SrDeveloper";
            db.Save(sneha);
            Console.WriteLine($"save upsert: sneha id {sneha.Id} now {db.SingleById<OrmEmployee>(sneha.Id).Role}");

            //Clean the extra row so the tx demo counts stay predictable.
            db.DeleteById<OrmEmployee>(sneha.Id);

            // Transaction commit: both inserts land together or not at all.
            using (var tx = db.OpenTransaction())
            {
                db.Insert(new OrmEmployee { Name = "sneha", Email = "sneha@mail.com", Role = "JrDeveloper" });
                db.Insert(new OrmEmployee { Name = "dhruvil", Email = "dhruvil@mail.com", Role = "JrDeveloper" });
                tx.Commit();
            }
            Console.WriteLine($"saved sneha and dhruvil together, rows now {db.Select<OrmEmployee>().Count}");

            // Transaction rollback: the throw discards the temp insert.
            // No explicit Rollback needed - disposing without Commit rolls back.
            try
            {
                using (var tx = db.OpenTransaction())
                {
                    db.Insert(new OrmEmployee { Name = "temp", Email = "temp@mail.com", Role = "JrDeveloper" });
                    throw new Exception("boom");
                }
            }
            catch
            {
                // Left empty on purpose: dispose without Commit already undid it.
            }
            Console.WriteLine($"tried adding temp but it failed, rows still {db.Select<OrmEmployee>().Count}");
        }

        Console.WriteLine("ormlite demo over");
        Console.WriteLine();
    }

    #endregion

    #region Private Members

    // Connection default matches CrudDemo / PortalFlow so one env var drives all.
    // Override with: PORTAL_DB_CONNECTION="Server=...;Database=...;Uid=...;Pwd=...;"
    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("PORTAL_DB_CONNECTION")
        ?? "Server=localhost;Database=appraisal_portal;Uid=root;Pwd=12345678;";

    #endregion
}

/// <summary>
/// Scratch employee row for this demo only. Overall tasks: give OrmLite a
/// minimal mapped table (id, name, email, role, manager) to query against.
/// Not the portal's real employee - just the same shape, smaller.
/// </summary>
public class OrmEmployee
{
    #region Public Properties

    /// <summary>Auto-increment PK. Example: 1 (ajay).</summary>
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    /// <summary>Display name. Example: "ajay".</summary>
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>UNIQUE mail. Example: "ajay@mail.com".</summary>
    [Required]
    [Unique]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Role string. Possible values: JrDeveloper, SrDeveloper, TeamLead.
    /// Example: "SrDeveloper".
    /// </summary>
    [Required]
    public string Role { get; set; } = string.Empty;

    /// <summary>Manager's id, null at the top. Example: khushi -> ajay's id.</summary>
    public int? ManagerId { get; set; }

    #endregion
}
