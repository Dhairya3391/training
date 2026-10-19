// Module: extension methods demo
// Purpose: add a display-name helper to string without touching the string class
// Description: ToDisplayName trims and capitalizes, usable on any string
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// String helpers for the portal. The "this" on the first parameter
/// is what makes it an extension method — it lets us write
/// name.ToDisplayName() as if it were built into string.
/// </summary>
public static class PortalStringExtensions
{
    #region Public Methods

    /// <summary>
    /// Trims and capitalizes the first letter, so "  ajay " becomes "Ajay".
    /// </summary>
    /// <param name="value">raw name</param>
    public static string ToDisplayName(this string value)
    {
        var clean = value.Trim().ToLower();
        return char.ToUpper(clean[0]) + clean[1..];
    }

    #endregion
}

/// <summary>
/// Runs the extension-methods demo and prints the result.
/// </summary>
public static class ExtensionMethodsDemo
{
    #region Public Methods

    /// <summary>
    /// Calls the ToDisplayName extension. Called once from
    /// Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Extension Methods");

        Console.WriteLine($"display: {"  ajay ".ToDisplayName()}");

        Console.WriteLine();
    }

    #endregion
}
