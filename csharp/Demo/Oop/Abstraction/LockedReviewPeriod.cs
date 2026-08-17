namespace AppraisalPortal.Training.Oop.Abstraction;

// added sealed here mostly to see what it does - stops anyone (including
// future me) from inheriting off this and adding stuff to it. figured a
// locked quarter (reviewPeriod.isLocked = true) is a decent excuse to use
// it, since that's already meant to be "done, don't touch"
public sealed class LockedReviewPeriod(string quarterLabel)
{
    public string QuarterLabel { get; } = quarterLabel;

    public override string ToString() =>
        $"{QuarterLabel} is locked - sealed, cannot be inherited from.";
}
