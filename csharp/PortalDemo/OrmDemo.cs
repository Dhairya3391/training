// OrmLite feature demo: tables, CRUD, raw SQL, transactions.
// Shows what OrmLite does for us vs hand-written ADO.NET.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using ServiceStack.DataAnnotations;
using ServiceStack.Data;
using System.Data;

public static class OrmDemo
{
    #region Public Methods

    public static void Run()
    {
        Console.WriteLine("showing what ormlite does");

        var factory = new OrmLiteConnectionFactory(ConnectionString, MySqlDialect.Provider);
        using (var db = factory.OpenDbConnection())
        {
            // 1. Schema
            db.DropAndCreateTable<OrmEmployee>();
            Console.WriteLine("made OrmEmployee table fresh");

            // 2. Insert with auto-increment
            var e1 = new OrmEmployee { Name = "ajay", Email = "ajay@mail.com", Role = "SrDeveloper" };
            var e2 = new OrmEmployee { Name = "khushi", Email = "khushi@mail.com", Role = "JrDeveloper" };
            long id1 = db.Insert(e1, selectIdentity: true);
            long id2 = db.Insert(e2, selectIdentity: true);
            e1.Id = (int)id1;
            e2.Id = (int)id2;
            Console.WriteLine($"added ajay with id {e1.Id} and khushi with id {e2.Id}");

            // 3. Select all
            var all = db.Select<OrmEmployee>();
            Console.WriteLine($"total rows now {all.Count}");

            // 4. Select with Where
            var srs = db.Select<OrmEmployee>(e => e.Role == "SrDeveloper");
            Console.WriteLine($"found {srs.Count} senior developers");

            // 5. SingleById
            var one = db.SingleById<OrmEmployee>(e1.Id);
            Console.WriteLine($"looked up id {e1.Id} and got {one.Name}");

            // 6. Update
            one.Role = "TeamLead";
            db.Update(one);
            Console.WriteLine($"changed ajay role to {db.SingleById<OrmEmployee>(e1.Id).Role}");

            // 7. Delete
            db.DeleteById<OrmEmployee>(e2.Id);
            Console.WriteLine($"deleted khushi, rows left {db.Select<OrmEmployee>().Count}");

            // 8. Raw SQL
            var count = db.SqlScalar<int>("SELECT COUNT(id) FROM OrmEmployee");
            Console.WriteLine($"count with raw sql gives {count}");

            // 9. SqlList
            var rows = db.SqlList<Dictionary<string, object>>("SELECT name, role FROM OrmEmployee");
            foreach (var r in rows)
            {
                Console.WriteLine($"{r["name"]} works as {r["role"]}");
            }

            // 10. Transaction commit
            using (var tx = db.OpenTransaction())
            {
                db.Insert(new OrmEmployee { Name = "sneha", Email = "sneha@mail.com", Role = "JrDeveloper" }, selectIdentity: true);
                db.Insert(new OrmEmployee { Name = "dhruvil", Email = "dhruvil@mail.com", Role = "JrDeveloper" }, selectIdentity: true);
                tx.Commit();
            }
            Console.WriteLine($"saved sneha and dhruvil together, rows now {db.Select<OrmEmployee>().Count}");

            // 11. Transaction rollback
            try
            {
                using (var tx = db.OpenTransaction())
                {
                    db.Insert(new OrmEmployee { Name = "temp", Email = "temp@mail.com", Role = "JrDeveloper" }, selectIdentity: true);
                    throw new Exception("boom");
                }
            }
            catch { 
                // no need to do anything here, transaction will rollback automatically on dispose because we didn't call tx.Commit()
                // no need to rollback explicitly, OrmLite will handle it for us because we are using a using statement.
                // if we didn't use a using statement, we would have to call tx.Rollback() explicitly.
            }
            Console.WriteLine($"tried adding temp but it failed, rows still {db.Select<OrmEmployee>().Count}");
        }

        Console.WriteLine("ormlite demo over");
        Console.WriteLine();
    }

    #endregion

    #region Private Members

    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("PORTAL_DB_CONNECTION")
        ?? "Server=localhost;Database=appraisal_portal;Uid=root;Pwd=12345678;";

    #endregion
}

public class OrmEmployee
{
    [AutoIncrement]
    [PrimaryKey]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Unique]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    public int? ManagerId { get; set; }
}
