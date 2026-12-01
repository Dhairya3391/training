// Module: sealed class demo
// Purpose: show a class nobody can inherit from, using a locked quarter
// Description: a locked review period is done and must not be extended,
//   hence sealed.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Abstraction;

/// <summary>
/// Sealed so nobody (including future me) can inherit off it and extend
/// a finished quarter. A locked period with reviewPeriod.isLocked = true
/// felt like the honest use case — "done, don't touch".
/// </summary>
public sealed class LockedReviewPeriod(string quarterLabel)
{
    #region Public Properties

    /// <summary>
    /// Quarter this lock covers. Possible values: any quarter label,
    /// e.g. 'Q4 FY26'.
    /// </summary>
    public string QuarterLabel { get; } = quarterLabel;

    #endregion

    #region Public Methods

    /// <summary>
    /// Confirms the period is locked and sealed. Called from
    /// AbstractionDemo.Run (via Console.WriteLine). Process: formats the
    /// label into a locked message.
    /// </summary>
    /// <returns>string like "Q4 FY26 is locked - sealed, cannot be
    /// inherited from."</returns>
    public override string ToString() =>
        $"{QuarterLabel} is locked - sealed, cannot be inherited from.";

    #endregion
}
