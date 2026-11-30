// Interactive console menu. Pick what to run, or run all.
// run with: dotnet run --project csharp/PortalDemo
// Author: dhairya

using AppraisalPortal.PortalDemo;

Console.WriteLine("Appraisal portal demo");
Console.WriteLine();

while (true)
{
    Console.WriteLine("What do you want to run?");
    Console.WriteLine("  1. OrmLite demo (ORM features)");
    Console.WriteLine("  2. CRUD demo (raw MySql.Data ADO.NET)");
    Console.WriteLine("  3. MySqlContext demo (context + crypto)");
    Console.WriteLine("  4. Portal flow (8-step appraisal walkthrough)");
    Console.WriteLine("  5. Run all");
    Console.WriteLine("  0. Exit");
    Console.Write("Pick: ");

    string? choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice?.Trim())
    {
        case "1":
            OrmDemo.Run();
            break;
        case "2":
            CrudDemo.Run();
            break;
        case "3":
            MySqlContextDemo.Run();
            break;
        case "4":
            PortalFlow.Run();
            break;
        case "5":
            OrmDemo.Run();
            CrudDemo.Run();
            MySqlContextDemo.Run();
            PortalFlow.Run();
            break;
        case "0":
            Console.WriteLine("Bye.");
            return;
        default:
            Console.WriteLine("Invalid choice, try again.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Press Enter to go back to the menu...");
    Console.ReadLine();
    Console.WriteLine();
}
