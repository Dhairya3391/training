// Module: interfaces demo, email sender
// Purpose: one INotifier implementation that pretends to send email
// Description: prints to console; the point is the swappable contract,
//   not delivery.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// "Sends" by email — really just a console print, enough to prove the
/// caller only depends on INotifier.
/// </summary>
public class EmailNotifier : INotifier
{
    #region Public Methods

    /// <summary>
    /// Sends through email. Called from InterfaceDemo.Run via INotifier.
    /// Process: writes one formatted line to the console.
    /// </summary>
    /// <param name="recipient">string, destination handle, e.g. 'hardd'.
    /// Same meaning for every notifier, see INotifier.</param>
    /// <param name="message">string, body text, e.g. 'ajay submitted a new
    /// review for Q1 FY27.'</param>
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"Email to {recipient}: {message}");

    #endregion
}
