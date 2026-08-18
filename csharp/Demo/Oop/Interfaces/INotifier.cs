namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Tried to pick an example where an abstract class wouldn't really make
/// sense, since I already did that in Oop/Abstraction. Email and Slack
/// don't share any actual code, just the one method - that's basically the
/// difference between interface and abstract class as I understand it so
/// far.
/// </summary>
public interface INotifier
{
    /// <summary>
    /// Purpose: send a message to someone, however this notifier does that.
    /// </summary>
    /// <param name="recipient">who the message is for</param>
    /// <param name="message">the text to send</param>
    void Notify(string recipient, string message);
}
