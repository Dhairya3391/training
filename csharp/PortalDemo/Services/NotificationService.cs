// Module: Services / NotificationService
// Purpose: Fan-out hub so callers notify once and reach every channel.
// Description: Wires EmailNotifier + SlackNotifier by default. I kept the
//   list private and fixed because the demo has no config file; a real app
//   would inject INotifier list instead. Both channels always fire.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Single-call notification entry. Overall tasks: define Notify so flow
/// steps stay channel-agnostic.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Tasks: send to all registered channels.
    /// Called From: PortalFlow hire/review/lock steps.
    /// </summary>
    /// <param name="recipient">Data type string. Possible values: user name, "all". Example: "ajay".</param>
    /// <param name="message">Data type string. Example: "Q1 FY27 is now locked.".</param>
    void Notify(string recipient, string message);
}

/// <summary>
/// Default hub over Email + Slack. Overall tasks: hold channels and loop.
/// </summary>
public class NotificationService : INotificationService
{
    #region Private Members

    /// <summary>
    /// The channels fanned out to. Fixed pair in demo; inject for real use.
    /// Example: [EmailNotifier, SlackNotifier].
    /// </summary>
    private readonly List<INotifier> _notifiers;

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: wire the two console channels.
    /// Called From: PortalFlow.Run setup.
    /// Process logic: plain new-ups; no config lookup here on purpose.
    /// </summary>
    public NotificationService()
    {
        _notifiers = new List<INotifier>
        {
            new EmailNotifier(),
            new SlackNotifier()
        };
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: deliver to every channel in order.
    /// Called From: UpwardReview + Lock steps.
    /// Process logic: simple foreach; first failure would skip the rest,
    /// acceptable for console demos but retry-worthy in production.
    /// </summary>
    /// <param name="recipient">Data type string. Example: "all".</param>
    /// <param name="message">Data type string. Example: "Q1 FY27 is now locked.".</param>
    public void Notify(string recipient, string message)
    {
        // Purpose of loop: one caller line reaches N channels.
        foreach (var n in _notifiers)
        {
            n.Notify(recipient, message);
        }
    }

    #endregion
}
