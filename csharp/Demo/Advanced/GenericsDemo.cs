// Module: generics demo
// Purpose: one box class and one method that work for any type
// Description: Box of string next to Box of decimal, plus the lists the portal lives on
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// A tiny generic box — holds any one value, same logic whatever
/// the type is. Real-life use: a reusable result wrapper, e.g.
/// a lookup that returns either an employee or a review.
/// </summary>
/// <typeparam name="T">the type of value stored</typeparam>
public class Box<T>
{
    #region Public Properties

    /// <summary>
    /// The wrapped value. The whole point of the class is that this type
    /// varies per use, a name in one demo and an effort number in the next.
    /// </summary>
    public T Value { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a box holding the given value.
    /// </summary>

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
/// Runs the generics demo and prints the result to the console.
/// </summary>
public static class GenericsDemo
{
    #region Public Methods

    /// <summary>
    /// Shows a generic class plus a generic collection
    /// (List of contributions). Called once from Program.cs.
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
    /// Returns the larger of two values of any comparable type.
    /// </summary>
    public static T Max<T>(T a, T b) where T : IComparable<T> =>
        a.CompareTo(b) >= 0 ? a : b;

    #endregion
}
