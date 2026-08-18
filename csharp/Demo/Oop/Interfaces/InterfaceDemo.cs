namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Runs the interface demo and prints the result to the console.
/// </summary>
public static class InterfaceDemo
{
    #region Public Methods

    /// <summary>
    /// Purpose: entry point for this topic's demo, called once from
    /// Program.cs. Not called from a GUI - console training demo only.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("== Interfaces ==");

        List<INotifier> notifiers = [new EmailNotifier(), new SlackNotifier()];
        foreach (var notifier in notifiers)
        {
            notifier.Notify("hardd", "ajay submitted a new review for Q1 FY27.");
        }

        Console.WriteLine();
    }

    #endregion
}
