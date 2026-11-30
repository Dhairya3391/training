// Notification service. Sends through all registered channels.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public interface INotificationService
{
    void Notify(string recipient, string message);
}

public class NotificationService : INotificationService
{
    #region Private Members

    private readonly List<INotifier> _notifiers;

    #endregion

    #region Constructors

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

    public void Notify(string recipient, string message)
    {
        foreach (var n in _notifiers)
        {
            n.Notify(recipient, message);
        }
    }

    #endregion
}
