namespace AppraisalPortal.Training.AccessModifiers;

// notes to self on the 4 modifiers, easiest ones first:
// public    - anyone, anywhere, even other assemblies
// private   - only this exact class (default if you don't write anything)
// internal  - anywhere in this project, but not from another assembly
// protected - this class + whatever inherits from it
internal class AccessLevelShowcase
{
    public string Role = "SrDeveloper";
    private string _passwordHash = "hashed-value";
    protected int YearsOfExperience = 3;
    internal string TeamName = "Platform";

    public string DescribePrivateAccess() =>
        $"_passwordHash is only readable from inside the class: {_passwordHash}";
}

internal class SeniorAccessLevelShowcase : AccessLevelShowcase
{
    // this only compiles because YearsOfExperience is protected, not private -
    // tried it as private first just to see the error, VS wasn't happy about it
    public string DescribeProtectedAccess() =>
        $"YearsOfExperience is visible to a derived class: {YearsOfExperience}";
}

public static class AccessModifiersDemo
{
    public static void Run()
    {
        Console.WriteLine("== Access Modifiers ==");

        var employee = new AccessLevelShowcase();
        Console.WriteLine($"public   Role     -> {employee.Role}");
        Console.WriteLine($"internal TeamName -> {employee.TeamName} (ok: same assembly)");
        Console.WriteLine(employee.DescribePrivateAccess());
        // employee._passwordHash     -> red squiggly, private is class-only
        // employee.YearsOfExperience -> also red squiggly, protected needs a derived class

        var lead = new SeniorAccessLevelShowcase();
        Console.WriteLine(lead.DescribeProtectedAccess());
        Console.WriteLine();
    }
}
