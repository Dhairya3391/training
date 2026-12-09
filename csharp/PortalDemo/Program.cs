// Module: Program (console entry point)
// Purpose: Offer the interactive demo menu for PortalDemo.
// Description: Top-level statements only, no classes here. Loops the
//   1-5 / 0 menu and dispatches to OrmDemo, CrudDemo,
//   MySqlContextDemo and PortalFlow. Choice "5" runs everything
//   in menu order for a full walkthrough.
// Original Author: dhairya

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

    // Possible values: "0"-"5" (anything else falls to default
    // retry). Example: "4" runs PortalFlow only.
    string? choice = Console.ReadLine();
    Console.WriteLine();

    // One case per demo. I keep "5" as fall-through calls rather
    // than a helper so the run order is obvious here.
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
        // null = stdin closed (piped/CI run); exit instead of looping forever.
        case "0":
        case null:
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
