// Module: dynamic type demo
// Purpose: show where dynamic helps and where it bites
// Description: a loose review object works until a misspelled member fails at runtime
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Runs the dynamic-type demo and prints the result.
/// Real-life use: reading a loose JSON payload or a COM/Excel cell
/// whose type you only know at runtime. Limitation: no compile-time
/// checking — a typo blows up only when the line runs.
/// </summary>
public static class DynamicDemo
{
    #region Public Methods

    /// <summary>
    /// Shows dynamic working, then the runtime error you
    /// get when the member does not exist. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("dynamic");

        dynamic review = new System.Dynamic.ExpandoObject();
        review.Rating = 4;
        Console.WriteLine($"rating: {review.Rating}");

        try
        {
            Console.WriteLine(review.TypoField);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"typo fails only at runtime: {ex.GetType().Name}");
        }

        Console.WriteLine();
    }

    #endregion
}
