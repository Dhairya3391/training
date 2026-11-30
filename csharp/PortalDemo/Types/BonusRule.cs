// OOP types: abstract bonus rules, sealed locked quarter, notifier interface.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

// Base bonus rule. Never created directly, each role fills in its own Check.
public abstract class BonusRule
{
    #region Public Properties

    public string DisplayName { get; private set; }

    #endregion

    #region Constructors

    protected BonusRule(string displayName)
    {
        DisplayName = displayName;
    }

    #endregion

    #region Public Methods

    public abstract string Check(decimal totalEffort, double avgRating);

    #endregion
}

public sealed class DeveloperBonus : BonusRule
{
    #region Constructors

    public DeveloperBonus(string displayName) : base(displayName)
    {
    }

    #endregion

    #region Public Methods

    public override string Check(decimal totalEffort, double avgRating)
    {
        if (totalEffort >= 20 && avgRating >= 4.0)
        {
            return DisplayName + ": eligible (needs 20h and 4.0)";
        }
        return DisplayName + ": not eligible (needs 20h and 4.0)";
    }

    #endregion
}

public sealed class LeadBonus : BonusRule
{
    #region Constructors

    public LeadBonus(string displayName) : base(displayName)
    {
    }

    #endregion

    #region Public Methods

    public override string Check(decimal totalEffort, double avgRating)
    {
        // Leads unblock others instead of logging hours, so effort is ignored.
        if (avgRating >= 4.2)
        {
            return DisplayName + ": eligible (needs 4.2 team rating)";
        }
        return DisplayName + ": not eligible (needs 4.2 team rating)";
    }

    #endregion
}

// A finished quarter. Sealed because a locked quarter should not be extended.
public sealed class LockedQuarter
{
    #region Public Properties

    public string Label { get; private set; }

    #endregion

    #region Constructors

    public LockedQuarter(string label)
    {
        Label = label;
    }

    #endregion

    #region Public Methods

    public override string ToString()
    {
        return Label + " is locked, sealed so nothing extends it.";
    }

    #endregion
}

// Email and Slack share no code, just this one method.
public interface INotifier
{
    void Notify(string recipient, string message);
}

public sealed class EmailNotifier : INotifier
{
    #region Public Methods

    public void Notify(string recipient, string message)
    {
        Console.WriteLine("    [email to " + recipient + "] " + message);
    }

    #endregion
}

public sealed class SlackNotifier : INotifier
{
    #region Public Methods

    public void Notify(string recipient, string message)
    {
        Console.WriteLine("    [slack to " + recipient + "] " + message);
    }

    #endregion
}
