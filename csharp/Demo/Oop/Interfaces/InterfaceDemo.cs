// Module: interfaces demo runner
// Purpose: notify through both senders using only the INotifier contract
// Description: entry point for this topic, called once from Program.cs.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Drives the interface demo. The list is typed as INotifier on purpose —
/// that's the whole lesson, the loop below never names a concrete class.
/// </summary>
public static class InterfaceDemo
{
    #region Public Methods

    /// <summary>
    /// Runs the topic. Called from Program.cs, once at startup.
    /// Process: puts Email + Slack behind one contract list, then notifies
    /// through each in turn.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Interfaces");

        List<INotifier> notifiers = [new EmailNotifier(), new SlackNotifier()];

        // Purpose of loop: same call, different sender — proves the caller
        // depends on the contract, not the class.
        foreach (var notifier in notifiers)
        {
            notifier.Notify("hardd", "ajay submitted a new review for Q1 FY27.");
        }

        Console.WriteLine();
    }

    #endregion
}
