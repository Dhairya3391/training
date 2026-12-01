// Module: interfaces demo, contract
// Purpose: define notification as a contract with no shared code
// Description: Email and Slack share only this method, which is why this is
//   an interface rather than an abstract class (see the Abstraction folder).
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Interfaces;

/// <summary>
/// Picked this example because an abstract class wouldn't fit — Email and
/// Slack share no real code, just one method. That's the interface vs
/// abstract class split as I understand it so far.
/// </summary>
public interface INotifier
{
    /// <summary>
    /// Sends one message through this notifier. Called from
    /// InterfaceDemo.Run (via the INotifier contract, never the concrete
    /// class). Process depends on the implementation — console print here.
    /// </summary>
    /// <param name="recipient">string, who gets it. Possible values: a login
    /// or handle, e.g. 'hardd'.</param>
    /// <param name="message">string, the text to send. Possible values: any
    /// short notice, e.g. 'ajay submitted a new review for Q1 FY27.'</param>
    void Notify(string recipient, string message);
}
