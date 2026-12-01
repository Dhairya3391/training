// Module: Common / PortalExceptions
// Purpose: Typed failures the flow actually wants to catch separately.
// Description: Services throw these for expected domain blocks (locked
//   quarter, missing row, bad permission); Result.Fail covers the rest.
//   Splitting them lets PortalFlow catch PermissionDeniedException alone
//   while letting real bugs bubble.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Base for all portal domain errors. Overall tasks: mark "we meant to
/// throw this" apart from NullReference-style bugs.
/// </summary>
public class PortalException : Exception
{
    #region Constructors

    /// <summary>Tasks: forward the message to Exception.</summary>
    /// <param name="message">Data type string. Example: "quarter 9 not found".</param>
    public PortalException(string message) : base(message) { }

    #endregion
}

/// <summary>
/// Quarter is frozen. Overall tasks: explain why an insert was refused.
/// </summary>
public class QuarterLockedException : PortalException
{
    #region Constructors

    /// <summary>
    /// Tasks: build "this quarter is locked, X".
    /// Called From: PortalContext insert paths after the IsLocked check.
    /// </summary>
    /// <param name="quarterLabel">Data type string. Example: "Q1 FY27".</param>
    public QuarterLockedException(string quarterLabel)
        : base("this quarter is locked, " + quarterLabel) { }

    #endregion
}

/// <summary>
/// Role lacks a grant. Overall tasks: say who tried to do what.
/// </summary>
public class PermissionDeniedException : PortalException
{
    #region Constructors

    /// <summary>
    /// Tasks: build "ROLE may not ACTION".
    /// Called From: PermissionService.LockPeriod guard.
    /// </summary>
    /// <param name="role">Data type string. Possible values: any EnmEmployeeRole name. Example: "TeamLead".</param>
    /// <param name="permission">Data type string. Example: "lock a period".</param>
    public PermissionDeniedException(string role, string permission)
        : base(role + " may not " + permission) { }

    #endregion
}

/// <summary>
/// Input failed domain rules. Overall tasks: flag bad values early.
/// </summary>
public class ValidationException : PortalException
{
    #region Constructors

    /// <summary>Tasks: pass the rule text through.</summary>
    /// <param name="message">Data type string. Example: "rating must be 1-5".</param>
    public ValidationException(string message) : base(message) { }

    #endregion
}

/// <summary>
/// Row id has no match. Overall tasks: name the entity + id sought.
/// </summary>
public class EntityNotFoundException : PortalException
{
    #region Constructors

    /// <summary>
    /// Tasks: build "ENTITY ID not found".
    /// Called From: context insert guards (period lookup) and services.
    /// </summary>
    /// <param name="entity">Data type string. Possible values: "quarter", "developer", etc. Example: "quarter".</param>
    /// <param name="id">Data type int. Example: 99.</param>
    public EntityNotFoundException(string entity, int id)
        : base(entity + " " + id + " not found") { }

    #endregion
}
