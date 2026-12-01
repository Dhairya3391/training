// Module: PortalFlow (end-to-end appraisal walkthrough)
// Purpose: Run the portal's 9 printed steps against a fresh DB.
// Description: Mirrors project/demo/flow_demo.sql using services for rules
//   and PortalContext for storage. Multi-step flow: reset > seed org+Q1 (tx)
//   > hire+login > log work > upward review > team grid > appraisal report >
//   lock (denied TL, allowed PL) > open Q2 > lock-guard proof > leftovers
//   (generics, dynamic, JSON/XML/files, streams, CRUD recap). Pauses between
//   steps so you can read along; Leftovers cleans its temp files.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

/// <summary>
/// Scripted demo driver. Overall tasks: seed once, then walk the nine
/// appraisal steps in order, printing what each proves.
/// </summary>
public static class PortalFlow
{
    #region Public Methods

    /// <summary>
    /// Tasks: reset, seed, run steps 1-9, print finish.
    /// Called From: Program menu ("4") and "5 run all".
    /// Process logic: one OrmLite factory + one PortalContext (using);
    /// services share that context; Pause splits output. Leftovers runs
    /// last since it creates/deletes temp files + demo rows.
    /// </summary>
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

    /// <summary>
    /// Tasks: build the org + Q1 + baseline rows atomically.
    /// Called From: Run once, before any step.
    /// Process logic: single tx; ids flow parent-to-child (leads first so
    /// ManagerId FKs resolve). Chain: dhairya &gt; hardd &gt; ajay/mansi &gt;
    /// khushi (under ajay). Q1 FY27 = 2026-04-01..06-30. Two contributions +
    /// one Upward review give later steps something to aggregate.
    /// </summary>
    /// <param name="ctx">Data type PortalContext, open.</param>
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

    /// <summary>
    /// Tasks: hire sneha under ajay + prove login good/bad passwords.
    /// Called From: Run step 1.
    /// Process logic: insert employee, attach user row with SHA256 hash
    /// (demo-grade unsalted here; real path is CryptoHelper). ok = user
    /// found; bad = wrong hash mismatches. Example: sneha id 7.
    /// </summary>
    /// <param name="ctx">Data type PortalContext.</param>
    /// <param name="notifier">Data type INotificationService (unused here, kept for symmetry).</param>
    private static void HireAndLogin(PortalContext ctx, INotificationService notifier)
    {
        var ajay = ctx.GetEmployees().First(e => e.Name == "ajay");

        var sneha = ctx.InsertEmployee(new PortalEmployee { Name = "sneha", Email = "sneha@mail.com", Role = "JrDeveloper", ManagerId = ajay.Id });
        ctx.InsertUser(new PortalUser { EmployeeId = sneha.Id, Username = "sneha", PasswordHash = Hash("anypassword") });

        var ok = ctx.GetUserByUsername("sneha") != null;
        var bad = ctx.GetUserByUsername("sneha") == null || Hash("wrong") != ctx.GetUserByUsername("sneha").PasswordHash;
        Console.WriteLine($"hired sneha under ajay with id {sneha.Id}, login passed {ok} and wrong password was blocked {bad}");
    }

    /// <summary>
    /// Tasks: log sneha's 3h Development via the service (quarter derived).
    /// Called From: Run step 2.
    /// Process logic: request carries WorkDate 2026-06-25; service maps it
    /// to Q1 FY27 itself. Prints effort/date/period or Fail reason.
    /// </summary>
    /// <param name="ctx">Data type PortalContext (for sneha lookup).</param>
    /// <param name="service">Data type IContributionService.</param>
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

    /// <summary>
    /// Tasks: sneha rates ajay 5 stars; direction stamps Upward; notify ajay.
    /// Called From: Run step 3.
    /// Process logic: service derives Upward from chart (sneha below ajay),
    /// inserts, then fan-out notify. Fail branch prints Error instead.
    /// </summary>
    /// <param name="ctx">Data type PortalContext (id + quarter lookups).</param>
    /// <param name="service">Data type IReviewService.</param>
    /// <param name="notifier">Data type INotificationService for the "new review" ping.</param>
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

    /// <summary>
    /// Tasks: show ajay's direct-report grid for Q1.
    /// Called From: Run step 4.
    /// Process logic: service filters Q1 contributions to ajay's reports,
    /// orders by date. Prints "N rows with name effort worktype; ...".
    /// </summary>
    /// <param name="ctx">Data type PortalContext (ajay + q1 lookups).</param>
    /// <param name="service">Data type IReportService.</param>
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

    /// <summary>
    /// Tasks: print per-developer appraisal + two bonus-rule verdicts.
    /// Called From: Run step 5.
    /// Process logic: GetAppraisalReport aggregates (effort + avg); loop
    /// prints each line; then DeveloperBonus on ajay's real totals and
    /// LeadBonus on (0, 4.0) show role rules differ. Example: ajay 4.5h avg 4.5.
    /// </summary>
    /// <param name="ctx">Data type PortalContext (q1 lookup).</param>
    /// <param name="service">Data type IReportService.</param>
    private static void Report(PortalContext ctx, IReportService service)
    {
        var q1 = ctx.GetPeriods().First(p => p.QuarterLabel == "Q1 FY27");

        var result = service.GetAppraisalReport(q1.Id);
        if (result.IsSuccess)
        {
            var rows = result.Value!;
            Console.WriteLine($"appraisal report for Q1 in period {q1.Id}");
            // Purpose of loop: one console line per developer row.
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

    /// <summary>
    /// Tasks: prove only ProjectLead can lock (TL denied, PL allowed).
    /// Called From: Run step 6.
    /// Process logic: try TL first inside try/catch to print denial, then
    /// PL for real + LockedQuarter print + notify all. I check the lock
    /// here because the guard lives in PermissionService, not the caller.
    /// </summary>
    /// <param name="ctx">Data type PortalContext (q1 lookup).</param>
    /// <param name="service">Data type IPermissionService.</param>
    /// <param name="notifier">Data type INotificationService for the locked broadcast.</param>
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

    /// <summary>
    /// Tasks: open Q2 FY27 (2026-07-01..09-30) for post-lock work.
    /// Called From: Run step 7.
    /// </summary>
    /// <param name="ctx">Data type PortalContext.</param>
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

    /// <summary>
    /// Tasks: prove the lock bites (Q2 open accepts, Q1 locked rejects).
    /// Called From: Run step 8.
    /// Process logic: two service calls with dates in different quarters;
    /// WorkDate decides the quarter, so 07-05 lands Q2 (ok) and 06-28 lands
    /// locked Q1 (Fail). Prints both verdicts on one line.
    /// </summary>
    /// <param name="ctx">Data type PortalContext (sneha + quarter lookups).</param>
    /// <param name="service">Data type IContributionService.</param>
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

    /// <summary>
    /// Tasks: grab-bag proving generics, ORM lookup, dynamic, files/streams,
    /// and service CRUD in one place.
    /// Called From: Run step 9 (last, since it makes + deletes temp data).
    /// Process logic: 1) Box-T + Max-T; 2) GetContributionsByDeveloper sum;
    /// 3) ExpandoObject typo caught at runtime; 4) JSON report to temp file
    /// + XML sample appended, first line read back; 5) binary header, record
    /// and MemoryStream sizes; 6) insert/update/delete via service with count
    /// diff; 7) best-effort temp cleanup. Each prints its own proof line.
    /// </summary>
    /// <param name="ctx">Data type PortalContext.</param>
    /// <param name="contributionService">Data type IContributionService for the CRUD recap.</param>
    /// <param name="reviewService">Data type IReviewService (kept for signature symmetry).</param>
    private static void Leftovers(PortalContext ctx, IContributionService contributionService, IReviewService reviewService)
    {
        // Generics: Box-T holds any type, Max-T works for any comparable.
        var ajay = ctx.GetEmployees().First(e => e.Name == "ajay");
        var found = new Box<PortalEmployee>(ajay);
        Console.WriteLine($"generics demo boxed {found.Value.Name} and max effort is {PortalKit.Max(4.5m, 3.0m):F2} hours");

        // ORM-style query through the context, no raw SQL.
        var ajayContribs = ctx.GetContributionsByDeveloper(ajay.Id);
        Console.WriteLine($"orm style lookup found ajay with {ajayContribs.Count} rows totaling {ajayContribs.Sum(c => c.Effort):F2} hours");

        // Dynamic: review payload from an external API with varying shape.
        // Typo member binds only at runtime, hence the try/catch below.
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

        // Serialization + files: JSON report out, XML sample appended, read back.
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

        // Streams in depth: raw header, typed record, in-memory buffer.
        var binDir = Path.Combine(Path.GetTempPath(), "portal_bin");
        Directory.CreateDirectory(binDir);
        var binPath = Path.Combine(binDir, "evidence.bin");
        using (var fs = new FileStream(binPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
        {
            // Magic bytes so the read-back proves positioning works.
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

        // CRUD recap via service: insert, bump effort, count before/after delete.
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

        // Best-effort only; demo must not fail if temp is already gone.
        try
        {
            File.Delete(path);
            Directory.Delete(binDir, true);
        }
        catch { }
    }

    #endregion

    #region Private Methods — helpers

    /// <summary>
    /// Tasks: print a banner and wait for Enter (pacing for demos).
    /// Called From: Run between every step.
    /// </summary>
    /// <param name="message">Data type string, the "done" line. Example: "Step 4 done: team grid".</param>
    private static void Pause(string message)
    {
        Console.WriteLine();
        Console.WriteLine(message);
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
        Console.WriteLine();
    }

    /// <summary>
    /// Tasks: demo-grade SHA256 hex of a password (unsalted here).
    /// Called From: HireAndLogin only. Real logins should use
    /// CryptoHelper.HashPassword (salted); this stays so the flow file
    /// needs no extra dependency for its one check.
    /// </summary>
    /// <param name="password">Data type string. Example: "anypassword".</param>
    /// <returns>Uppercase hex digest.</returns>
    private static string Hash(string password)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(password);
        byte[] hash = System.Security.Cryptography.SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }

    /// <summary>
    /// Tasks: object to single-line XML for the Leftovers sample.
    /// Called From: Leftovers XML append.
    /// Process logic: XmlSerializer to StringWriter, then strip CR/LF so
    /// the file stays one sample per line. Example: XmlReportDto ajay row.
    /// </summary>
    /// <param name="obj">Data type object, XML-serializable with default ctor. Example: XmlReportDto.</param>
    /// <returns>Single-line XML.</returns>
    private static string ToXml(object obj)
    {
        var ser = new XmlSerializer(obj.GetType());
        using (var w = new StringWriter())
        {
            ser.Serialize(w, obj);
            return w.ToString().Replace("\r", "").Replace("\n", "");
        }
    }

    /// <summary>
    /// Connection string. Env PORTAL_DB_CONNECTION wins (CI/docker),
    /// else local root fallback used across all demos.
    /// </summary>
    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("PORTAL_DB_CONNECTION")
        ?? "Server=localhost;Database=appraisal_portal;Uid=root;Pwd=12345678;";

    #endregion
}
