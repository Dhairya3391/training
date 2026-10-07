// Module: get/set properties demo
// Purpose: compare a plain auto-property against one with real validation logic
// Description: role is checked against the same role list the database uses
// Author: dhairya
namespace AppraisalPortal.Training.Properties;

/// <summary>
/// A developer's profile info - mostly here to compare a plain
/// auto-property against one with real get/set logic behind it.
/// </summary>
public class EmployeeProfile
{
    #region Private Members

    private static readonly string[] AllowedRoles =
    [
        "JrDeveloper", "SrDeveloper", "TeamLead",
        "AssistantProjectLead", "ProjectLead", "ProjectArchitect"
    ];

    private string _role = "JrDeveloper";

    #endregion

    #region Public Properties

    /// <summary>
    /// Plain auto-property, no logic - compiler makes the backing field
    /// for you.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// init instead of set : can only be set while the object is being
    /// constructed, locked after that. found this while looking for a
    /// "half-readonly" property, seems like the right fit for an email.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// This is the "real" property with a backing field and custom set
    /// logic, vs Name above which is just a plain auto-property. checks
    /// against the same list of roles as the enum on the employee table
    /// in mysql, so a bad role gets caught here in code too, not just at
    /// the db.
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
    /// No set at all here, just computed from Name and Role whenever it's
    /// read.
    /// </summary>
    public string DisplayLabel => $"{Name} ({Role})";

    #endregion
}

/// <summary>
/// Runs the get/set properties demo and prints the result to the console.
/// </summary>
public static class GetSetDemo
{
    #region Public Methods

    /// <summary>
    /// Runs this topic's demo, called once from Program.cs.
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
