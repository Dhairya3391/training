// Module: interfaces demo, Slack sender
// Purpose: second INotifier implementation so the runner can swap senders freely
// Description: prints to console, proves the caller depends on the contract only
// Author: dhairya
namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Sends a notification by "Slack" (just prints to console for this demo).
/// </summary>
public class SlackNotifier : INotifier
{
    #region Public Methods

    /// <summary>
    /// Sends through this notifier. Recipient and message mean the same
    /// for every notifier, see INotifier.
    /// </summary>
    /// <param name="recipient">who the message is for</param>
    /// <param name="message">the text to send</param>
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"Slack message to {recipient}: {message}");

    #endregion
}
