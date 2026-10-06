// Module: interfaces demo, contract
// Purpose: define notification as a contract with no shared code
// Description: Email and Slack share only this method, which is why this is an
//   interface rather than an abstract class, see the Abstraction folder
// Author: dhairya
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
    /// Sends a message to someone, however this notifier does that.
    /// </summary>
    void Notify(string recipient, string message);
}
