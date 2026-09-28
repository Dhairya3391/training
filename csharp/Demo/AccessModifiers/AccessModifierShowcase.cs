// Module: scope and accessibility demo
// Purpose: show what each access modifier actually restricts
// Description: one property per modifier, plus a derived class proving protected access
// Author: dhairya
namespace AppraisalPortal.Training.AccessModifiers;

/// <summary>
/// Small class just to see what each of the 4 access modifiers actually
/// restricts, one property per modifier.
/// </summary>
internal class AccessLevelShowcase
{
    #region Private Members

    // notes to self on the 4 modifiers, easiest ones first:
    // public    - anyone, anywhere, even other assemblies
    // private   - only this exact class (default if you don't write anything)
    // internal  - anywhere in this project, but not from another assembly
    // protected - this class + whatever inherits from it
    private string _passwordHash = "hashed-value";

    #endregion

    #region Public Properties

    /// <summary>
    /// Anyone can read/set this, from any assembly.
    /// </summary>
    public string Role { get; set; } = "SrDeveloper";

    /// <summary>
    /// Only this class, and anything that inherits from it, can read/set this.
    /// </summary>
    protected int YearsOfExperience { get; set; } = 3;

    /// <summary>
    /// Anywhere in this project (this .csproj) can read/set this, just not
    /// from another assembly.
    /// </summary>
    internal string TeamName { get; set; } = "Platform";

    #endregion

    #region Public Methods

    /// <summary>
    /// Shows that _passwordHash is reachable from in here, even
    /// though nothing outside this class can touch it directly.
    /// </summary>
    /// <returns>a message including the private field's value</returns>
    public string DescribePrivateAccess() =>
        $"_passwordHash is only readable from inside the class: {_passwordHash}";

    #endregion
}

/// <summary>
/// Inherits AccessLevelShowcase just to prove YearsOfExperience (protected
/// on the base class) is reachable from here.
/// </summary>
internal class SeniorAccessLevelShowcase : AccessLevelShowcase
{
    #region Public Methods

    /// <summary>
    /// Shows YearsOfExperience is reachable here because it's
    /// protected on the base class, not private.
    /// </summary>
    /// <returns>a message including the inherited protected property</returns>
    public string DescribeProtectedAccess() =>
        $"YearsOfExperience is visible to a derived class: {YearsOfExperience}";

    #endregion
}

/// <summary>
/// Runs the access modifier demo and prints the result to the console.
/// </summary>
public static class AccessModifiersDemo
{
    #region Public Methods

    /// <summary>
    /// Runs this topic's demo, called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Access Modifiers");

        var employee = new AccessLevelShowcase();
        Console.WriteLine($"Anyone can see the public role: {employee.Role}");
        Console.WriteLine($"Same project, so the internal team is visible too: {employee.TeamName}");
        Console.WriteLine(employee.DescribePrivateAccess());
        // _passwordHash cannot be touched here, private means class only.
        // YearsOfExperience cannot be touched here either, protected needs a derived class.

        var lead = new SeniorAccessLevelShowcase();
        Console.WriteLine(lead.DescribeProtectedAccess());
        Console.WriteLine();
    }

    #endregion
}
