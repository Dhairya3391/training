// Module: Types / BonusRule + notifiers
// Purpose: Small OOP showcase (abstract, sealed, interface) the flow prints.
// Description: BonusRule hierarchy decides bonus text per role; LockedQuarter
//   is sealed on purpose; INotifier lets Email/Slack stay interchangeable.
//   PortalFlow.Report and PortalFlow.Lock exercise these directly.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Base bonus rule, never new-ed directly. Overall tasks: name the rule
/// and force each role to define its own eligibility Check.
/// </summary>
public abstract class BonusRule
{
    #region Public Properties

    /// <summary>Who this rule speaks about. Example: "ajay", "hardd".</summary>
    public string DisplayName { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: remember the display name.
    /// Called From: DeveloperBonus / LeadBonus ctors.
    /// </summary>
    /// <param name="displayName">Data type string. Example: "ajay".</param>
    protected BonusRule(string displayName)
    {
        DisplayName = displayName;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: answer eligible/not-eligible text for one appraisal line.
    /// Called From: PortalFlow.Report bonus check.
    /// </summary>
    /// <param name="totalEffort">Data type decimal, summed hours. Example: 4.5m.</param>
    /// <param name="avgRating">Data type double, 0-5. Example: 4.5.</param>
    /// <returns>Human verdict. Example: "ajay: eligible (needs 20h and 4.0)".</returns>
    public abstract string Check(decimal totalEffort, double avgRating);

    #endregion
}

/// <summary>
/// Developer bonus: hours AND rating both matter. Overall tasks: apply
/// the 20h + 4.0 bar used in the flow demo.
/// </summary>
public sealed class DeveloperBonus : BonusRule
{
    #region Constructors

    /// <summary>
    /// Tasks: pass the name up to BonusRule.
    /// Called From: PortalFlow.Report rules array.
    /// </summary>
    /// <param name="displayName">Data type string. Example: "ajay".</param>
    public DeveloperBonus(string displayName) : base(displayName)
    {
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: eligible only when effort &gt;= 20 and rating &gt;= 4.0.
    /// Called From: PortalFlow.Report console line.
    /// Process logic: single AND gate; message always states the bar so
    /// the printout is self-explaining. Example: (4.5, 4.5) = not eligible.
    /// </summary>
    /// <param name="totalEffort">Data type decimal. Example: 4.5m.</param>
    /// <param name="avgRating">Data type double. Example: 4.5.</param>
    /// <returns>Eligible/not-eligible text.</returns>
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

/// <summary>
/// Lead bonus: team rating only. Overall tasks: reflect that leads unblock
/// rather than log hours, so effort is deliberately ignored.
/// </summary>
public sealed class LeadBonus : BonusRule
{
    #region Constructors

    /// <summary>
    /// Tasks: pass the name up to BonusRule.
    /// Called From: PortalFlow.Report rules array.
    /// </summary>
    /// <param name="displayName">Data type string. Example: "hardd".</param>
    public LeadBonus(string displayName) : base(displayName)
    {
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: eligible when team avg &gt;= 4.2 (effort ignored by design).
    /// Called From: PortalFlow.Report console line.
    /// Example: Check(0, 4.0) = not eligible.
    /// </summary>
    /// <param name="totalEffort">Data type decimal, unused. Example: 0m.</param>
    /// <param name="avgRating">Data type double. Example: 4.0.</param>
    /// <returns>Eligible/not-eligible text.</returns>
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

/// <summary>
/// A finished quarter label. Overall tasks: tiny sealed value the Lock step
/// prints; sealed so nobody extends "locked" semantics later.
/// </summary>
public sealed class LockedQuarter
{
    #region Public Properties

    /// <summary>Frozen label. Example: "Q1 FY27".</summary>
    public string Label { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: capture the label.
    /// Called From: PortalFlow.Lock print.
    /// </summary>
    /// <param name="label">Data type string. Example: "Q1 FY27".</param>
    public LockedQuarter(string label)
    {
        Label = label;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: render "X is locked..." sentence.
    /// </summary>
    /// <returns>Display text. Example: "Q1 FY27 is locked, sealed so nothing extends it.".</returns>
    public override string ToString()
    {
        return Label + " is locked, sealed so nothing extends it.";
    }

    #endregion
}

/// <summary>
/// One-method channel contract. Overall tasks: let NotificationService fan
/// out without knowing Email vs Slack details.
/// </summary>
public interface INotifier
{
    /// <summary>
    /// Tasks: deliver one message on this channel.
    /// Called From: NotificationService.Notify loop.
    /// </summary>
    /// <param name="recipient">Data type string. Possible values: user name or "all". Example: "ajay".</param>
    /// <param name="message">Data type string. Example: "you got a new Upward review".</param>
    void Notify(string recipient, string message);
}

/// <summary>
/// Console email stand-in. Overall tasks: prefix [email to X] lines.
/// </summary>
public sealed class EmailNotifier : INotifier
{
    #region Public Methods

    /// <summary>
    /// Tasks: print the email-styled line.
    /// Called From: NotificationService fan-out.
    /// </summary>
    /// <param name="recipient">Data type string. Example: "ajay".</param>
    /// <param name="message">Data type string.</param>
    public void Notify(string recipient, string message)
    {
        Console.WriteLine("    [email to " + recipient + "] " + message);
    }

    #endregion
}

/// <summary>
/// Console Slack stand-in. Overall tasks: prefix [slack to X] lines.
/// </summary>
public sealed class SlackNotifier : INotifier
{
    #region Public Methods

    /// <summary>
    /// Tasks: print the slack-styled line.
    /// Called From: NotificationService fan-out.
    /// </summary>
    /// <param name="recipient">Data type string. Example: "all".</param>
    /// <param name="message">Data type string.</param>
    public void Notify(string recipient, string message)
    {
        Console.WriteLine("    [slack to " + recipient + "] " + message);
    }

    #endregion
}
