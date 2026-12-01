// Module: generics demo
// Purpose: one box class and one method that work for any type
// Description: Box of string next to Box of decimal, plus the lists the
//   portal lives on.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// A tiny generic box — same logic whatever the type. Think reusable result
/// wrapper: a lookup returning an employee in one place, a review next.
/// </summary>
/// <typeparam name="T">Type of the wrapped value. Possible values: any type,
/// e.g. string ('ajay') or decimal (4.5m).</typeparam>
public class Box<T>
{
    #region Public Properties

    /// <summary>
    /// The wrapped value. Type varies per use — a name here, an effort
    /// number there. That's the whole point of the class.
    /// </summary>
    public T Value { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Wraps the given value.
    /// </summary>
    /// <param name="value">Value to hold. Possible values: any T,
    /// e.g. 'ajay' for Box of string.</param>

    // this one is arrow syntax style
    // public Box(T value) => Value = value;

    // this one is brackets style
    public Box(T value)
    {
        Value = value;
    }

    #endregion
}

/// <summary>
/// Generic class, generic collection, generic method — the three shapes in
/// one run.
/// </summary>
public static class GenericsDemo
{
    #region Public Methods

    /// <summary>
    /// Boxes a name and an effort, lists developers, takes a Max. Called
    /// from Program.cs, once at startup.
    /// Process: Box of string + Box of decimal, List of string print, then
    /// Max(4.5m, 3.0m). Worked example for Max: 4.5m wins, prints 4.5.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Generics");

        var nameBox = new Box<string>("ajay");
        var effortBox = new Box<decimal>(4.5m);
        Console.WriteLine($"boxes: {nameBox.Value}, {effortBox.Value}");

        // Generic collection every portal list uses.
        var developers = new List<string> { "ajay", "khushi" };
        Console.WriteLine($"developers: {string.Join(", ", developers)}");

        // Generic method: same Max works for int, decimal, ...
        Console.WriteLine($"max effort: {Max(4.5m, 3.0m)}");

        Console.WriteLine();
    }

    /// <summary>
    /// Larger of two comparable values. Called from Run.
    /// Process: CompareTo, return the winner. Worked example: Max(4.5m,
    /// 3.0m) returns 4.5m.
    /// </summary>
    /// <typeparam name="T">Any comparable type, e.g. decimal or int.</typeparam>
    /// <param name="a">First value, e.g. 4.5m.</param>
    /// <param name="b">Second value, e.g. 3.0m.</param>
    /// <returns>The larger of a and b.</returns>
    public static T Max<T>(T a, T b) where T : IComparable<T> =>
        a.CompareTo(b) >= 0 ? a : b;

    #endregion
}
