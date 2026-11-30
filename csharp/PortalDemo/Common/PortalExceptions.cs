// Custom exceptions for expected failure paths. Services throw these,
// the flow catches them and prints. Keeps error handling explicit.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public class PortalException : Exception
{
    public PortalException(string message) : base(message) { }
}

public class QuarterLockedException : PortalException
{
    public QuarterLockedException(string quarterLabel)
        : base("this quarter is locked, " + quarterLabel) { }
}

public class PermissionDeniedException : PortalException
{
    public PermissionDeniedException(string role, string permission)
        : base(role + " may not " + permission) { }
}

public class ValidationException : PortalException
{
    public ValidationException(string message) : base(message) { }
}

public class EntityNotFoundException : PortalException
{
    public EntityNotFoundException(string entity, int id)
        : base(entity + " " + id + " not found") { }
}
