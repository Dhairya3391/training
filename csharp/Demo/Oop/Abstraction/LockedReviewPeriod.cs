namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// Added sealed here mostly to see what it does - stops anyone (including
/// future me) from inheriting off this and adding stuff to it. figured a
/// locked quarter (reviewPeriod.isLocked = true) is a decent excuse to use
/// it, since that's already meant to be "done, don't touch".
/// </summary>
public sealed class LockedReviewPeriod(string quarterLabel)
{
    #region Public Properties

    /// <summary>
    /// The quarter this locked period represents, e.g. "Q4 FY26".
    /// </summary>
    public string QuarterLabel { get; } = quarterLabel;

    #endregion

    #region Public Methods

    /// <summary>
    /// Purpose: prints a message confirming the period is locked and sealed.
    /// </summary>
    /// <returns>a human-readable status message</returns>
    public override string ToString() =>
        $"{QuarterLabel} is locked - sealed, cannot be inherited from.";

    #endregion
}
