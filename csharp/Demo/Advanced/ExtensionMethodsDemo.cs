// Module: extension methods demo
// Purpose: add a display-name helper to string without touching string
// Description: ToDisplayName trims and capitalizes, usable on any string.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Portal string helpers. The "this" on the first parameter is what turns a
/// plain static into an extension — lets us write name.ToDisplayName() as
/// if string grew the method itself.
/// </summary>
public static class PortalStringExtensions
{
    #region Public Methods

    /// <summary>
    /// Trims and capitalizes the first letter. Called from
    /// ExtensionMethodsDemo.Run.
    /// Process: Trim, lowercase, upper first char. Worked example:
    /// "  ajay " becomes "Ajay".
    /// </summary>
    /// <param name="value">string raw name. Possible values: any padded or
    /// mixed-case name, e.g. '  ajay '.</param>
    /// <returns>string display form, e.g. 'Ajay'.</returns>
    public static string ToDisplayName(this string value)
    {
        var clean = value.Trim().ToLower();
        return char.ToUpper(clean[0]) + clean[1..];
    }

    #endregion
}

/// <summary>
/// One-call demo for the helper above. Kept tiny — the extension is the
/// lesson, not the runner.
/// </summary>
public static class ExtensionMethodsDemo
{
    #region Public Methods

    /// <summary>
    /// Calls ToDisplayName once. Called from Program.cs, once at startup.
    /// Process: formats "  ajay " and prints the result.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Extension Methods");

        Console.WriteLine($"display: {"  ajay ".ToDisplayName()}");

        Console.WriteLine();
    }

    #endregion
}
