// Module: scope and accessibility demo
// Purpose: show what each access modifier actually restricts
// Description: one property per modifier, plus a derived class proving
//   protected access. No live data, just Console output.
// Original Author: dhairya
namespace AppraisalPortal.Training.AccessModifiers;

/// <summary>
/// One property per modifier so you can see the restriction in one place.
/// I wrote this after mixing up internal vs protected — this layout finally
/// made it stick.
/// </summary>
internal class AccessLevelShowcase
{
    #region Private Members

    // Quick notes to self, easiest first:
    // public    - anyone, anywhere, even other assemblies
    // private   - only this exact class (default if you write nothing)
    // internal  - anywhere in this project, not from another assembly
    // protected - this class + whatever inherits from it

    // Hashed secret, e.g. "hashed-value". string, never null here.
    // Private because nothing outside this class has any business reading it.
    private string _passwordHash = "hashed-value";

    #endregion

    #region Public Properties

    /// <summary>
    /// Freely readable/writable. Possible values: any short string,
    /// e.g. 'SrDeveloper'.
    /// </summary>
    public string Role { get; set; } = "SrDeveloper";

    /// <summary>
    /// This class plus derived classes only. Possible values: any int,
    /// e.g. 3 years.
    /// </summary>
    protected int YearsOfExperience { get; set; } = 3;

    /// <summary>
    /// Anywhere in this .csproj, not from another assembly.
    /// Possible values: any team name, e.g. 'Platform'.
    /// </summary>
    internal string TeamName { get; set; } = "Platform";

    #endregion

    #region Public Methods

    /// <summary>
    /// Proves _passwordHash is reachable from inside the class even though
    /// nothing outside can touch it. Called from AccessModifiersDemo.Run.
    /// Process: just formats the private field into a message.
    /// </summary>
    /// <returns>string message including the hash, e.g. "_passwordHash is
    /// only readable from inside the class: hashed-value".</returns>
    public string DescribePrivateAccess() =>
        $"_passwordHash is only readable from inside the class: {_passwordHash}";

    #endregion
}

/// <summary>
/// Exists only to prove the protected member above is reachable from a
/// derived class. No new state of its own.
/// </summary>
internal class SeniorAccessLevelShowcase : AccessLevelShowcase
{
    #region Public Methods

    /// <summary>
    /// Reads the inherited protected property to prove it is visible here.
    /// Called from AccessModifiersDemo.Run. Process: formats the inherited
    /// value into a message.
    /// </summary>
    /// <returns>string message with the years value, e.g. "YearsOfExperience
    /// is visible to a derived class: 3".</returns>
    public string DescribeProtectedAccess() =>
        $"YearsOfExperience is visible to a derived class: {YearsOfExperience}";

    #endregion
}

/// <summary>
/// Entry point for this topic. Prints each accessibility case in turn.
/// </summary>
public static class AccessModifiersDemo
{
    #region Public Methods

    /// <summary>
    /// Runs the topic. Called from Program.cs, once at startup.
    /// Process: creates both classes above, prints public/internal values
    /// directly, then prints the two Describe* messages that reach the
    /// hidden members legally.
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
