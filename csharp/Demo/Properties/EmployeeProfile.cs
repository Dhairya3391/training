// Module: get/set properties demo
// Purpose: compare a plain auto-property against one with validation logic
// Description: Role is checked against the same role list the database uses,
//   so a bad value fails here in code, not just at insert time.
// Original Author: dhairya
namespace AppraisalPortal.Training.Properties;

/// <summary>
/// A developer's profile, mostly to feel the difference between a plain
/// auto-property and one with real logic behind it. Took me a while to see
/// why you'd bother with a backing field — the Role setter below is why.
/// </summary>
public class EmployeeProfile
{
    #region Private Members

    // The only roles the setter accepts. string[], fixed list, e.g.
    // 'SrDeveloper'. Mirrors the ENUM on the employee table in mysql.
    private static readonly string[] AllowedRoles =
    [
        "JrDeveloper", "SrDeveloper", "TeamLead",
        "AssistantProjectLead", "ProjectLead", "ProjectArchitect"
    ];

    // Backing field for Role. string, always one of AllowedRoles,
    // e.g. 'JrDeveloper' initially.
    private string _role = "JrDeveloper";

    #endregion

    #region Public Properties

    /// <summary>
    /// Plain auto-property, no logic — compiler makes the backing field.
    /// Possible values: any string, e.g. 'ajay'.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// init instead of set, so it locks after construction. I went with
    /// this for email after looking for a "half-readonly" option.
    /// Possible values: any string, e.g. 'ajay@mail.com'.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// The "real" property: custom setter validates against AllowedRoles.
    /// Possible values: one of 'JrDeveloper', 'SrDeveloper', 'TeamLead',
    /// 'AssistantProjectLead', 'ProjectLead', 'ProjectArchitect',
    /// e.g. 'SrDeveloper'. Anything else throws.
    /// </summary>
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

    /// <summary>
    /// Computed from Name + Role on every read, e.g. "ajay (SrDeveloper)".
    /// No setter at all.
    /// </summary>
    public string DisplayLabel => $"{Name} ({Role})";

    #endregion
}

/// <summary>
/// Entry point for this topic. Shows a good Role and one rejected value.
/// </summary>
public static class GetSetDemo
{
    #region Public Methods

    /// <summary>
    /// Runs the topic. Called from Program.cs, once at startup.
    /// Process: builds a profile with a valid role, prints its label,
    /// then tries an invalid role ('Intern') to show the setter guard.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Properties (get/set)");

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

    #endregion
}
