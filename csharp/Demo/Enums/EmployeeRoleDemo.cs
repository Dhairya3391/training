// Module: enumerations demo
// Purpose: show the six employee roles as a type instead of loose strings
// Description: converts both ways to the matching text the database column stores
// Author: dhairya
namespace AppraisalPortal.Training.Enums;

/// <summary>
/// The 6 roles an employee can have - mirrors the role ENUM on the
/// employee table in mysql, just typed in C# instead of validated only
/// at insert time. Named enmEmployeeRole, not EmployeeRoleEnum - that's
/// the prefix style the C# guidelines doc uses (checked the commenting
/// examples doc too, real code there does the same thing, e.g.
/// enmCreditOrDebit).
/// </summary>
public enum enmEmployeeRole
{
    /// <summary>
    /// 'JrDeveloper' - entry level, no direct reports.
    /// </summary>
    JrDeveloper,

    /// <summary>
    /// 'SrDeveloper' - experienced individual contributor, no direct reports.
    /// </summary>
    SrDeveloper,

    /// <summary>
    /// 'TeamLead' - manages a small group of developers.
    /// </summary>
    TeamLead,

    /// <summary>
    /// 'AssistantProjectLead' - one level under ProjectLead.
    /// </summary>
    AssistantProjectLead,

    /// <summary>
    /// 'ProjectLead' - owns the project, top of the org chart in this demo.
    /// </summary>
    ProjectLead,

    /// <summary>
    /// 'ProjectArchitect' - technical authority, not necessarily a manager.
    /// </summary>
    ProjectArchitect = 999
}

/// <summary>
/// Runs the enum demo and prints the result to the console.
/// </summary>
public static class EnumDemo
{
    #region Public Methods

    /// <summary>
    /// Shows converting the enum to/from the same text mysql
    /// stores in the role column, since that's how it'll actually get used
    /// once the db layer is wired up. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Enum");

        var role = enmEmployeeRole.SrDeveloper;
        Console.WriteLine($"role as C# enum: {role}");

        // ToString() gives back the exact same text mysql's ENUM column stores
        var roleForDb = role.ToString();
        Console.WriteLine($"role as db string: {roleForDb}");

        // and the other way round, e.g. after reading a row back from the db
        var parsedBack = Enum.Parse<enmEmployeeRole>("JrDeveloper");
        Console.WriteLine($"parsed back from db string: {parsedBack}");

        Console.WriteLine();
    }

    #endregion
}
