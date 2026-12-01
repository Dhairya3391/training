// Module: dynamic type demo
// Purpose: show where dynamic helps and where it bites
// Description: a loose review object works until a misspelled member fails
//   at runtime.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// dynamic in one screen: handy for loose JSON or COM/Excel cells whose
/// type you only learn at runtime — and risky for exactly that reason, no
/// compiler backstop. The typo below compiles fine and dies running.
/// </summary>
public static class DynamicDemo
{
    #region Public Methods

    /// <summary>
    /// Sets Rating on an ExpandoObject, then reads a missing member. Called
    /// from Program.cs, once at startup.
    /// Process: dynamic review.Rating = 4 prints fine; review.TypoField
    /// throws at runtime, caught and printed as the exception type name.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("dynamic");

        // Loose bag, members resolved at runtime. Rating is int, e.g. 4.
        dynamic review = new System.Dynamic.ExpandoObject();
        review.Rating = 4;
        Console.WriteLine($"rating: {review.Rating}");

        try
        {
            Console.WriteLine(review.TypoField); // misspelled on purpose
        }
        catch (Exception ex)
        {
            Console.WriteLine($"typo fails only at runtime: {ex.GetType().Name}");
        }

        Console.WriteLine();
    }

    #endregion
}
