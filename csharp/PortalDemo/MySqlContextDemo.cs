// mysql demo using my own MySqlContext, plus crypto wherever it fits.
// hashing for passwords, hmac to catch edits, aes for private text,
// rsa for tiny secrets and signatures.
// Author: dhairya

using AppraisalPortal.PortalDemo.Common;

namespace AppraisalPortal.PortalDemo;

using System.Security.Cryptography;

public static class MySqlContextDemo
{
    public static void Run()
    {
        Console.WriteLine("mysql context demo, with crypto where it actually helps");
        Console.WriteLine();

        using var ctx = new MySqlContext(ConnectionString);

        // fresh tables
        ctx.ResetSchema();
        Console.WriteLine("created tables fresh");

        // seed a few people and q1 together so it either all saves or nothing does
        ctx.RunInTransaction(c =>
        {
            var lead = new PortalEmployee { Name = "dhairya", Email = "dhairya@mail.com", Role = "ProjectLead" };
            c.InsertEmployee(lead);

            var tl = new PortalEmployee { Name = "hardd", Email = "hardd@mail.com", Role = "TeamLead", ManagerId = lead.Id };
            c.InsertEmployee(tl);

            var sr = new PortalEmployee { Name = "ajay", Email = "ajay@mail.com", Role = "SrDeveloper", ManagerId = tl.Id };
            c.InsertEmployee(sr);

            var jr = new PortalEmployee { Name = "khushi", Email = "khushi@mail.com", Role = "JrDeveloper", ManagerId = sr.Id };
            c.InsertEmployee(jr);

            var q1 = new PortalPeriod { QuarterLabel = "Q1 FY27", StartDate = new DateTime(2026, 4, 1), EndDate = new DateTime(2026, 6, 30) };
            c.InsertPeriod(q1);

            c.InsertContribution(new PortalContribution
            {
                DeveloperId = sr.Id,
                WorkType = "Development",
                Effort = 4.5m,
                WorkDate = new DateTime(2026, 5, 12),
                EvidenceLink = "https://picsum.photos/seed/contrib42/600/300",
                PeriodId = q1.Id
            });

            c.InsertReview(new PortalReview
            {
                FromEmployeeId = jr.Id,
                ToEmployeeId = sr.Id,
                Direction = "Upward",
                Comment = "ajay helped a lot",
                Rating = 4,
                PeriodId = q1.Id
            });
        });
        Console.WriteLine("seeded 4 people with q1 data, total employees " + ctx.CountEmployees());

        // normal employee crud through the context
        var sneha = new PortalEmployee { Name = "sneha", Email = "sneha@mail.com", Role = "JrDeveloper", ManagerId = 3 };
        ctx.InsertEmployee(sneha);
        Console.WriteLine("added sneha, she got id " + sneha.Id);

        var hired = ctx.GetEmployee(sneha.Id);
        Console.WriteLine("read her back, she is " + hired.Name + " working as " + hired.Role);

        hired.Role = "SrDeveloper";
        ctx.UpdateEmployee(hired);
        Console.WriteLine("promoted sneha, now she is " + ctx.GetEmployee(sneha.Id).Role);

        ctx.DeleteEmployee(sneha.Id);
        Console.WriteLine("deleted sneha, employees left " + ctx.CountEmployees());
        Console.WriteLine();

        // periods, contributions, reviews
        var q2 = new PortalPeriod { QuarterLabel = "Q2 FY27", StartDate = new DateTime(2026, 7, 1), EndDate = new DateTime(2026, 9, 30) };
        ctx.InsertPeriod(q2);
        Console.WriteLine("opened " + q2.QuarterLabel + " with id " + q2.Id);

        int ajayId = ctx.GetEmployees().First(e => e.Name == "ajay").Id;
        var work = new PortalContribution { DeveloperId = ajayId, WorkType = "Documentation", Effort = 2.0m, WorkDate = new DateTime(2026, 5, 20), PeriodId = 1 };
        ctx.InsertContribution(work);
        work.Effort = 2.5m;
        ctx.UpdateContribution(work);
        Console.WriteLine("logged docs work and fixed effort to " + ctx.GetContribution(work.Id).Effort + " hours");
        ctx.DeleteContribution(work.Id);
        Console.WriteLine("removed that extra work row again");

        var mansi = new PortalEmployee { Name = "mansi", Email = "mansi@mail.com", Role = "SrDeveloper", ManagerId = 2 };
        ctx.InsertEmployee(mansi);
        var peer = new PortalReview { FromEmployeeId = mansi.Id, ToEmployeeId = ajayId, Direction = "Peer", Comment = "solid work", Rating = 4, PeriodId = 1 };
        ctx.InsertReview(peer);
        peer.Rating = 5;
        ctx.UpdateReview(peer);
        Console.WriteLine("peer review updated to " + ctx.GetReview(peer.Id).Rating + " out of 5");
        ctx.DeleteReview(peer.Id);
        Console.WriteLine();

        // hashing, never keep plain passwords. salt makes same password look different.
        string stored = CryptoHelper.HashPassword("secret123");
        ctx.InsertUser(new PortalUser { EmployeeId = ajayId, Username = "ajay", PasswordHash = stored });
        var saved = ctx.GetUserByUsername("ajay")!;
        Console.WriteLine("saved ajay login as salted hash, not plain text");
        Console.WriteLine("right password passes " + CryptoHelper.VerifyPassword("secret123", saved.PasswordHash));
        Console.WriteLine("wrong password passes " + CryptoHelper.VerifyPassword("nope", saved.PasswordHash));
        ctx.DeleteUser(saved.Id);
        Console.WriteLine();

        // hmac, shared key that proves nobody edited the message
        byte[] hmacKey = CryptoHelper.NewHmacKey();
        string payload = "ajay did 4.5 hours dev in period 1";
        string tag = CryptoHelper.ComputeHmac(payload, hmacKey);
        Console.WriteLine("hmac on original message passes " + CryptoHelper.VerifyHmac(payload, tag, hmacKey));
        Console.WriteLine("hmac on edited message passes " + CryptoHelper.VerifyHmac(payload + " edited", tag, hmacKey));
        Console.WriteLine();

        // aes from rijndael, one key does both sides. random iv each time.
        // we keep the encrypted blob in review comment so db never sees plain text.
        byte[] aesKey = CryptoHelper.NewAesKey();
        string note = "needs help with joins, keep this private";
        string locked = CryptoHelper.AesEncrypt(note, aesKey);
        var secretReview = new PortalReview { FromEmployeeId = mansi.Id, ToEmployeeId = ajayId, Direction = "Peer", Comment = locked, Rating = 5, PeriodId = 1 };
        ctx.InsertReview(secretReview);
        string openedNote = CryptoHelper.AesDecrypt(ctx.GetReview(secretReview.Id).Comment!, aesKey);
        Console.WriteLine("aes note came back same " + (openedNote == note));
        ctx.DeleteReview(secretReview.Id);
        Console.WriteLine();

        // rsa 2048, key pair. public locks and checks, private opens and signs.
        // too slow for big data, just using it for a small token and a signature.
        using (RSA rsa = CryptoHelper.CreateRsa2048())
        {
            string token = "bonus ajay q1";
            string tokenLocked = CryptoHelper.RsaEncrypt(token, rsa);
            string tokenOpen = CryptoHelper.RsaDecrypt(tokenLocked, rsa);
            Console.WriteLine("rsa token came back same " + (tokenOpen == token));

            string report = "q1 locked by dhairya";
            string sign = CryptoHelper.RsaSign(report, rsa);
            Console.WriteLine("rsa signature on report passes " + CryptoHelper.RsaVerify(report, sign, rsa));
            Console.WriteLine("rsa signature on edited report passes " + CryptoHelper.RsaVerify(report + " edited", sign, rsa));
        }

        Console.WriteLine();
        Console.WriteLine("mysql context demo over");
        Console.WriteLine();
    }

    static string ConnectionString =>
        Environment.GetEnvironmentVariable("PORTAL_DB_CONNECTION")
        ?? "Server=localhost;Database=appraisal_portal;Uid=root;Pwd=12345678;";
}
