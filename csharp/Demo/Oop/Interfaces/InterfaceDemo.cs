// Module: interfaces demo runner
// Purpose: notify through both senders using only the INotifier contract
// Description: entry point for this topic, called once from Program.cs
// Author: dhairya
namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Runs the interface demo and prints the result to the console.
/// </summary>
public static class InterfaceDemo
{
    #region Public Methods

    /// <summary>
    /// Runs this topic's demo, called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Interfaces");

        List<INotifier> notifiers = [new EmailNotifier(), new SlackNotifier()];
        foreach (var notifier in notifiers)
        {
            notifier.Notify("hardd", "ajay submitted a new review for Q1 FY27.");
        }

        Console.WriteLine();
    }

    #endregion
}
