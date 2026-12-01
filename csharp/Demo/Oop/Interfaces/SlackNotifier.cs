// Module: interfaces demo, Slack sender
// Purpose: second INotifier implementation so the runner can swap senders
// Description: prints to console; proves the caller depends on the contract
//   only.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// "Sends" by Slack — same console-print trick as EmailNotifier, so the
/// demo can hold both behind one List of INotifier.
/// </summary>
public class SlackNotifier : INotifier
{
    #region Public Methods

    /// <summary>
    /// Sends through Slack. Called from InterfaceDemo.Run via INotifier.
    /// Process: writes one formatted line to the console.
    /// </summary>
    /// <param name="recipient">string, destination handle, e.g. 'hardd'.
    /// Same meaning for every notifier, see INotifier.</param>
    /// <param name="message">string, body text, e.g. 'ajay submitted a new
    /// review for Q1 FY27.'</param>
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"Slack message to {recipient}: {message}");

    #endregion
}
