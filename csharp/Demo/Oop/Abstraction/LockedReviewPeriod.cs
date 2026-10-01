// Module: sealed class demo
// Purpose: show a class nobody can inherit from, using a locked quarter as the example
// Description: a locked review period is done and must not be extended, hence sealed
// Author: dhairya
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
    /// Prints a message confirming the period is locked and sealed.
    /// </summary>
    public override string ToString() =>
        $"{QuarterLabel} is locked - sealed, cannot be inherited from.";

    #endregion
}
