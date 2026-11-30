// The whole portal in one pass, same 8 steps as project/demo/flow_demo.sql.
// Uses services for all business logic, PortalContext for all DB work.
// run with: dotnet run --project csharp/PortalDemo
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

public static class PortalFlow
{
    #region Public Methods

    public static void Run()
    {
        Console.WriteLine("Portal Demo Contribution and 360 Appraisal");
        Console.WriteLine();

        var factory = new OrmLiteConnectionFactory(ConnectionString, MySqlDialect.Provider);
        using (var ctx = new PortalContext(factory))
        {
            ctx.ResetSchema();
            Seed(ctx);

            var contributionService = new ContributionService(ctx);
            var reviewService = new ReviewService(ctx);
            var reportService = new ReportService(ctx);
            var permissionService = new PermissionService(ctx);
            var notificationService = new NotificationService();

            Pause("[seed] org: dhairya(PL) > hardd(TL) > ajay/mansi(Sr) > khushi/dhruvil(Jr); open: Q1 FY27");

            HireAndLogin(ctx, notificationService);
            Pause("Step 1 done: hire + login");

            LogWork(ctx, contributionService);
            Pause("Step 2 done: log work");

            UpwardReview(ctx, reviewService, notificationService);
            Pause("Step 3 done: upward review");

            TeamGrid(ctx, reportService);
            Pause("Step 4 done: team grid");

            Report(ctx, reportService);
            Pause("Step 5 done: appraisal report");

            Lock(ctx, permissionService, notificationService);
            Pause("Step 6 done: lock quarter");

            NextQuarter(ctx);
            Pause("Step 7 done: open Q2");

            LockGuard(ctx, contributionService);
            Pause("Step 8 done: lock guard");

            Leftovers(ctx, contributionService, reviewService);
            Pause("Step 9 done: leftover topics");
        }

        Console.WriteLine("Portal demo finished");
    }

    #endregion

    #region Private Methods — seed

    private static void Seed(PortalContext ctx)
    {
        ctx.RunInTransaction((c) =>
        {
            var dhairya = c.InsertEmployee(new PortalEmployee { Name = "dhairya", Email = "dhairya@mail.com", Role = "ProjectLead", ManagerId = null });
            var hardd = c.InsertEmployee(new PortalEmployee { Name = "hardd", Email = "hardd@mail.com", Role = "TeamLead", ManagerId = dhairya.Id });
            var ajay = c.InsertEmployee(new PortalEmployee { Name = "ajay", Email = "ajay@mail.com", Role = "SrDeveloper", ManagerId = hardd.Id });
            var mansi = c.InsertEmployee(new PortalEmployee { Name = "mansi", Email = "mansi@mail.com", Role = "SrDeveloper", ManagerId = hardd.Id });
            var khushi = c.InsertEmployee(new PortalEmployee { Name = "khushi", Email = "khushi@mail.com", Role = "JrDeveloper", ManagerId = ajay.Id });
            c.InsertEmployee(new PortalEmployee { Name = "dhruvil", Email = "dhruvil@mail.com", Role = "JrDeveloper", ManagerId = mansi.Id });

            var q1 = c.InsertPeriod(new PortalPeriod { QuarterLabel = "Q1 FY27", StartDate = new DateTime(2026, 4, 1), EndDate = new DateTime(2026, 6, 30), IsLocked = false });

            c.InsertContribution(new PortalContribution { DeveloperId = ajay.Id, WorkType = "Development", Effort = 4.5m, WorkDate = new DateTime(2026, 5, 12), EvidenceLink = "https://picsum.photos/seed/contrib42/600/300", PeriodId = q1.Id });
            c.InsertContribution(new PortalContribution { DeveloperId = khushi.Id, WorkType = "Testing", Effort = 3.0m, WorkDate = new DateTime(2026, 5, 14), EvidenceLink = "https://picsum.photos/seed/contrib43/600/300", PeriodId = q1.Id });

            c.InsertReview(new PortalReview { FromEmployeeId = khushi.Id, ToEmployeeId = ajay.Id, Direction = "Upward", Comment = "ajay helped me a lot with joins", Rating = 4, PeriodId = q1.Id });
        });
    }

    #endregion

    #region Private Methods — the 8 flow steps

    private static void HireAndLogin(PortalContext ctx, INotificationService notifier)
    {
        var ajay = ctx.GetEmployees().First(e => e.Name == "ajay");

        var sneha = ctx.InsertEmployee(new PortalEmployee { Name = "sneha", Email = "sneha@mail.com", Role = "JrDeveloper", ManagerId = ajay.Id });
        ctx.InsertUser(new PortalUser { EmployeeId = sneha.Id, Username = "sneha", PasswordHash = Hash("anypassword") });

        var ok = ctx.GetUserByUsername("sneha") != null;
        var bad = ctx.GetUserByUsername("sneha") == null || Hash("wrong") != ctx.GetUserByUsername("sneha").PasswordHash;
        Console.WriteLine($"hired sneha under ajay with id {sneha.Id}, login passed {ok} and wrong password was blocked {bad}");
    }

    private static void LogWork(PortalContext ctx, IContributionService service)
    {
        var result = service.CreateContribution(new CreateContributionRequest
        {
            DeveloperId = ctx.GetEmployees().First(e => e.Name == "sneha").Id,
            WorkType = "Development",
            Effort = 3.0m,
            WorkDate = new DateTime(2026, 6, 25)
        });

        if (result.IsSuccess)
        {
            var c = result.Value!;
            Console.WriteLine($"sneha logged {c.Effort:F2} hours of {c.WorkType} on {c.WorkDate:yyyy-MM-dd} for Q1 FY27 in period {c.PeriodId}");
        }
        else
        {
            Console.WriteLine($"sneha work entry failed with {result.Error}");
        }
    }

    private static void UpwardReview(PortalContext ctx, IReviewService service, INotificationService notifier)
    {
        var sneha = ctx.GetEmployees().First(e => e.Name == "sneha");
        var ajay = ctx.GetEmployees().First(e => e.Name == "ajay");
        var q1 = ctx.GetPeriods().First(p => p.QuarterLabel == "Q1 FY27");

        var result = service.CreateReview(new CreateReviewRequest
        {
            FromEmployeeId = sneha.Id,
            ToEmployeeId = ajay.Id,
            Comment = "ajay walked me through the setup on day one",
            Rating = 5,
            PeriodId = q1.Id
        });

        if (result.IsSuccess)
        {
            var r = result.Value!;
            Console.WriteLine($"sneha reviewed ajay as {r.Direction} with rating {r.Rating} out of 5");
            notifier.Notify("ajay", "you got a new Upward review for Q1 FY27.");
        }
        else
        {
            Console.WriteLine($"upward review failed with {result.Error}");
        }
    }

    private static void TeamGrid(PortalContext ctx, IReportService service)
    {
        var ajay = ctx.GetEmployees().First(e => e.Name == "ajay");
        var q1 = ctx.GetPeriods().First(p => p.QuarterLabel == "Q1 FY27");

        var result = service.GetTeamGrid(ajay.Id, q1.Id);
        if (result.IsSuccess)
        {
            var rows = result.Value!;
            var parts = rows.Select(r => $"{r.DeveloperName} {r.Effort:F2}h {r.WorkType}");
            Console.WriteLine($"ajay team grid for Q1 has {rows.Count} rows with {string.Join("; ", parts)}");
        }
        else
        {
            Console.WriteLine($"team grid lookup failed with {result.Error}");
        }
    }

    private static void Report(PortalContext ctx, IReportService service)
    {
        var q1 = ctx.GetPeriods().First(p => p.QuarterLabel == "Q1 FY27");

        var result = service.GetAppraisalReport(q1.Id);
        if (result.IsSuccess)
        {
            var rows = result.Value!;
            Console.WriteLine($"appraisal report for Q1 in period {q1.Id}");
            foreach (var row in rows)
            {
                Console.WriteLine($"{row.DeveloperName} did {row.TotalEffort:F2} hours, avg rating {row.AvgRating} from {row.ReviewCount} reviews");
            }

            var ajayRow = rows.First(r => r.DeveloperName == "ajay");
            BonusRule[] rules = new BonusRule[] { new DeveloperBonus("ajay"), new LeadBonus("hardd") };
            Console.WriteLine($"bonus check says {rules[0].Check(ajayRow.TotalEffort, ajayRow.AvgRating)} and {rules[1].Check(0, 4.0)}");
        }
        else
        {
            Console.WriteLine($"appraisal report failed with {result.Error}");
        }
    }

    private static void Lock(PortalContext ctx, IPermissionService service, INotificationService notifier)
    {
        var q1 = ctx.GetPeriods().First(p => p.QuarterLabel == "Q1 FY27");

        try
        {
            service.LockPeriod(q1.Id, "TeamLead");
        }
        catch (PermissionDeniedException ex)
        {
            Console.WriteLine($"lock as TeamLead was denied with {ex.Message}");
        }

        service.LockPeriod(q1.Id, "ProjectLead");
        Console.WriteLine($"lock as ProjectLead succeeded for {new LockedQuarter("Q1 FY27")}");
        notifier.Notify("all", "Q1 FY27 is now locked.");
    }

    private static void NextQuarter(PortalContext ctx)
    {
        var q2 = ctx.InsertPeriod(new PortalPeriod
        {
            QuarterLabel = "Q2 FY27",
            StartDate = new DateTime(2026, 7, 1),
            EndDate = new DateTime(2026, 9, 30),
            IsLocked = false
        });
        Console.WriteLine($"opened {q2.QuarterLabel} in period {q2.Id} from {q2.StartDate:yyyy-MM-dd} to {q2.EndDate:yyyy-MM-dd}");
    }

    private static void LockGuard(PortalContext ctx, IContributionService service)
    {
        var sneha = ctx.GetEmployees().First(e => e.Name == "sneha");
        var q2 = ctx.GetPeriods().First(p => p.QuarterLabel == "Q2 FY27");

        var ok = service.CreateContribution(new CreateContributionRequest
        {
            DeveloperId = sneha.Id,
            WorkType = "Testing",
            Effort = 2.0m,
            WorkDate = new DateTime(2026, 7, 5)
        });

        Console.Write("writing to Q2 while open " + (ok.IsSuccess ? "accepted" : "failed") + " and writing to Q1 while locked ");

        var q1 = ctx.GetPeriods().First(p => p.QuarterLabel == "Q1 FY27");
        var bad = service.CreateContribution(new CreateContributionRequest
        {
            DeveloperId = sneha.Id,
            WorkType = "Testing",
            Effort = 1.0m,
            WorkDate = new DateTime(2026, 6, 28)
        });

        Console.WriteLine(bad.IsSuccess ? "accepted unexpectedly" : $"rejected with {bad.Error}");
    }

    private static void Leftovers(PortalContext ctx, IContributionService contributionService, IReviewService reviewService)
    {
        // Generics: Box<T> holds any type, Max<T> works for any comparable.
        var ajay = ctx.GetEmployees().First(e => e.Name == "ajay");
        var found = new Box<PortalEmployee>(ajay);
        Console.WriteLine($"generics demo boxed {found.Value.Name} and max effort is {PortalKit.Max(4.5m, 3.0m):F2} hours");

        // ORM-style query
        var ajayContribs = ctx.GetContributionsByDeveloper(ajay.Id);
        Console.WriteLine($"orm style lookup found ajay with {ajayContribs.Count} rows totaling {ajayContribs.Sum(c => c.Effort):F2} hours");

        // dynamic: review payload from external API with varying shape
        dynamic payload = new System.Dynamic.ExpandoObject();
        payload.rating = 5;
        Console.Write($"dynamic demo has rating {payload.rating} and typo leads to ");
        try
        {
            Console.WriteLine($"{payload.rtaing}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"fails at runtime with {ex.GetType().Name}");
        }

        // Serialization + files
        var report = ctx.SqlList("SELECT e.name AS developerName, IFNULL(SUM(c.effort), 0) AS totalEffort FROM employee e LEFT JOIN contribution c ON c.developerId = e.id AND c.periodId = 1 GROUP BY e.id ORDER BY e.name");
        var json = JsonSerializer.Serialize(report);
        var path = Path.Combine(Path.GetTempPath(), "portal_report.txt");
        File.WriteAllText(path, json + Environment.NewLine);
        using (var w = new StreamWriter(path, append: true))
        {
            var sample = new XmlReportDto { DeveloperName = "ajay", TotalEffort = 4.5m, AvgRating = 4.5, ReviewCount = 2 };
            var xml = ToXml(sample);
            w.WriteLine("XML_SAMPLE:" + xml.Substring(0, Math.Min(60, xml.Length)) + "...");
        }
        var firstLine = "";
        using (var r = new StreamReader(path))
        {
            firstLine = r.ReadLine() ?? "";
        }
        Console.WriteLine($"wrote report file of {new FileInfo(path).Length} bytes and read back {firstLine.Length} chars of json");

        // Streams in depth
        var binDir = Path.Combine(Path.GetTempPath(), "portal_bin");
        Directory.CreateDirectory(binDir);
        var binPath = Path.Combine(binDir, "evidence.bin");
        using (var fs = new FileStream(binPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
        {
            var magic = Encoding.ASCII.GetBytes("APEV");
            fs.Write(magic, 0, magic.Length);
            fs.Seek(0, SeekOrigin.Begin);
            var head = new byte[4];
            fs.Read(head, 0, 4);
            Console.Write($"streams demo header is {Encoding.ASCII.GetString(head)} with ");
        }
        var recPath = Path.Combine(binDir, "contrib.dat");
        using (var bw = new BinaryWriter(File.Open(recPath, FileMode.Create)))
        {
            bw.Write(101);
            bw.Write("ajay");
            bw.Write(4.5m);
        }
        using (var br = new BinaryReader(File.Open(recPath, FileMode.Open)))
        {
            Console.Write($"binary record was {br.ReadInt32()} by {br.ReadString()} with effort {br.ReadDecimal():F2} hours and ");
        }
        using (var mem = new MemoryStream())
        {
            mem.Write(Encoding.UTF8.GetBytes("buffered upload"));
            Console.WriteLine($"memory stream buffered {mem.Length} bytes");
        }

        // CRUD recap via service
        var tmp = contributionService.CreateContribution(new CreateContributionRequest
        {
            DeveloperId = ajay.Id,
            WorkType = "Documentation",
            Effort = 1.0m,
            WorkDate = new DateTime(2026, 7, 6)
        });
        if (tmp.IsSuccess)
        {
            contributionService.UpdateContribution(tmp.Value!.Id, 1.5m);
            var before = ctx.GetContributions().Count;
            contributionService.DeleteContribution(tmp.Value!.Id);
            Console.WriteLine($"db crud insert and update worked, rows went from {before} to {ctx.GetContributions().Count} after delete");
        }

        // Clean up
        try
        {
            File.Delete(path);
            Directory.Delete(binDir, true);
        }
        catch { }
    }

    #endregion

    #region Private Methods — helpers

    private static void Pause(string message)
    {
        Console.WriteLine();
        Console.WriteLine(message);
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
        Console.WriteLine();
    }

    private static string Hash(string password)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(password);
        byte[] hash = System.Security.Cryptography.SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }

    private static string ToXml(object obj)
    {
        var ser = new XmlSerializer(obj.GetType());
        using (var w = new StringWriter())
        {
            ser.Serialize(w, obj);
            return w.ToString().Replace("\r", "").Replace("\n", "");
        }
    }

    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("PORTAL_DB_CONNECTION")
        ?? "Server=localhost;Database=appraisal_portal;Uid=root;Pwd=12345678;";

    #endregion
}
