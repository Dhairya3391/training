// Module: Common / PortalKit
// Purpose: Tiny generic tools with no dependencies.
// Description: Box-T plus Max-T live here so demos can show generics
//   without dragging in a whole library. Nothing here touches the DB.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Holds one value of any type. Overall tasks: demo a generic class and
/// give lookups a "maybe empty" wrapper in flow leftovers.
/// </summary>
/// <typeparam name="T">Any type. Example: PortalEmployee.</typeparam>
public sealed class Box<T>
{
    #region Public Properties

    /// <summary>The wrapped value. Example: ajay's employee row.</summary>
    public T Value { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: store the initial value.
    /// Called From: PortalFlow.Leftovers demo.
    /// </summary>
    /// <param name="value">Data type T. Example: an employee object.</param>
    public Box(T value)
    {
        Value = value;
    }

    #endregion
}

/// <summary>
/// Generic algorithms. Overall tasks: shared comparable helpers.
/// </summary>
public static class PortalKit
{
    #region Public Methods

    /// <summary>
    /// Tasks: return whichever of a/b is bigger.
    /// Called From: PortalFlow.Leftovers (max effort demo).
    /// Process logic: CompareTo &gt;= 0 keeps a on ties, so the
    /// call is stable. Example: Max(4.5m, 3.0m) = 4.5m.
    /// </summary>
    /// <typeparam name="T">Any comparable. Possible values: decimal, int, string... Example: decimal.</typeparam>
    /// <param name="a">Data type T, first candidate. Example: 4.5m.</param>
    /// <param name="b">Data type T, second candidate. Example: 3.0m.</param>
    /// <returns>The larger (a on tie).</returns>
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
