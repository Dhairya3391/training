// Module: enumerations demo
// Purpose: show the six employee roles as a type instead of loose strings
// Description: converts both ways to the matching text the database column
//   stores, so C# and mysql stay in agreement.
// Original Author: dhairya
namespace AppraisalPortal.Training.Enums;

/// <summary>
/// The 6 roles an employee can have. Mirrors the role ENUM on the employee
/// table, just typed in C# instead of validated only at insert time. Named
/// enmEmployeeRole — kept the prefix style from the guidelines doc
/// (their example does enmCreditOrDebit the same way).
/// </summary>
public enum EnmEmployeeRole
{
    /// <summary>
    /// Junior developer. DB text: 'JrDeveloper'. Entry level, no reports.
    /// </summary>
    JrDeveloper,

    /// <summary>
    /// Senior developer. DB text: 'SrDeveloper'. Experienced IC, no reports.
    /// </summary>
    SrDeveloper,

    /// <summary>
    /// Team lead. DB text: 'TeamLead'. Manages a small group of developers.
    /// </summary>
    TeamLead,

    /// <summary>
    /// Assistant project lead. DB text: 'AssistantProjectLead'. One level
    /// under ProjectLead.
    /// </summary>
    AssistantProjectLead,

    /// <summary>
    /// Project lead. DB text: 'ProjectLead'. Owns the project.
    /// </summary>
    ProjectLead,

    /// <summary>
    /// Technical authority, not necessarily a manager. DB text:
    /// 'ProjectArchitect'. Value 999 keeps it apart from the 0-4 range on
    /// purpose, so legacy numeric mappings don't collide.
    /// </summary>
    ProjectArchitect = 999
}

/// <summary>
/// Entry point for this topic. Round-trips the enum to DB text and back.
/// </summary>
public static class EnumDemo
{
    #region Public Methods

    /// <summary>
    /// Runs the topic. Called from Program.cs, once at startup.
    /// Process: picks SrDeveloper, converts to string for the DB, then
    /// parses a DB string back — the two directions the real code needs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Enum");

        var role = EnmEmployeeRole.SrDeveloper;
        Console.WriteLine($"role as C# enum: {role}");

        // ToString() gives back the exact same text mysql's ENUM column stores
        var roleForDb = role.ToString();
        Console.WriteLine($"role as db string: {roleForDb}");

        // and the other way round, e.g. after reading a row back from the db
        var parsedBack = Enum.Parse<EnmEmployeeRole>("JrDeveloper");
        Console.WriteLine($"parsed back from db string: {parsedBack}");

        Console.WriteLine();
    }

    #endregion
}
