namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Sends a notification by "email" (just prints to console for this demo).
/// </summary>
public class EmailNotifier : INotifier
{
    #region Public Methods

    /// <summary>
    /// Purpose: prints an email-style notification line.
    /// </summary>
    /// <param name="recipient">who the message is for</param>
    /// <param name="message">the text to send</param>
    public void Notify(string recipient, string message) =>
        Console.WriteLine($"[Email -> {recipient}] {message}");

    #endregion
}
