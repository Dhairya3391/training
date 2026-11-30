// Generic helpers used across the portal.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

// Holds one value of any type. Used for lookups that may come back empty.
public sealed class Box<T>
{
    #region Public Properties

    public T Value { get; set; }

    #endregion

    #region Constructors

    public Box(T value)
    {
        Value = value;
    }

    #endregion
}

public static class PortalKit
{
    #region Public Methods

    // Returns whichever is bigger. Works for decimals, ints, anything comparable.
    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) >= 0)
        {
            return a;
        }
        return b;
    }

    #endregion
}
