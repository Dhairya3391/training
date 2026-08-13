namespace AppraisalPortal.Training.Properties;

public class EmployeeProfile
{
    // auto-property, no logic - compiler makes the backing field for you
    public string Name { get; set; } = string.Empty;

    // init instead of set : can only be set when the object is created,
    // locked after that. found this while looking for a "half-readonly"
    // property, seems like the right fit for something like an email
    public string Email { get; init; } = string.Empty;

    private static readonly string[] AllowedRoles =
    [
        "JrDeveloper", "SrDeveloper", "TeamLead",
        "AssistantProjectLead", "ProjectLead", "ProjectArchitect"
    ];

    private string _role = "JrDeveloper";

    // this is the "real" property with a backing field + custom set logic,
    // vs Name above which is just a plain auto-property. checks against the
    // same list of roles as the enum on the employee table in mysql, so a
    // bad role gets caught here in code too, not just at the db
    public string Role
    {
        get => _role;
        set
        {
            if (!AllowedRoles.Contains(value))
                throw new ArgumentException($"'{value}' is not a valid role.");
            _role = value;
        }
    }

    // no set at all here, just computed from the other two whenever it's read
    public string DisplayLabel => $"{Name} ({Role})";
}

public static class GetSetDemo
{
    public static void Run()
    {
        Console.WriteLine("== Properties (get/set) ==");

        var employee = new EmployeeProfile { Name = "ajay", Email = "ajay@mail.com", Role = "SrDeveloper" };
        Console.WriteLine(employee.DisplayLabel);

        try
        {
            employee.Role = "Intern"; // not in the allowed role list
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Rejected: {ex.Message}");
        }

        Console.WriteLine();
    }
}
