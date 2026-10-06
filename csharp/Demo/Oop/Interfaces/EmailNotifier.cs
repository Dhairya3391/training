// Module: interfaces demo, email sender
// Purpose: one INotifier implementation that pretends to send email
// Description: prints to console, the point is the swappable contract not delivery
// Author: dhairya
namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Sends a notification by "email" (just prints to console for this demo).
/// </summary>
public class EmailNotifier : INotifier
{
    #region Public Methods

    /// <summary>
    /// Sends through this notifier. Recipient and message mean the same
    /// for every notifier, see INotifier.
    /// </summary>
    /// <param name="recipient">who the message is for</param>
    /// <param name="message">the text to send</param>
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"Email to {recipient}: {message}");

    #endregion
}
