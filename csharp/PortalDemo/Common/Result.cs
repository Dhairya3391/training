// Module: Common / Result
// Purpose: Uniform success/failure wrapper so services return errors as values.
// Description: Expected problems (bad input, locked quarter) come back as
//   Fail with a message; only truly unexpected bugs throw. Callers branch
//   on IsSuccess instead of try/catch everywhere. Generic variant adds Value.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Non-generic outcome. Overall tasks: signal ok/fail plus a message
/// for void-style operations like Delete.
/// </summary>
public class Result
{
    #region Public Properties

    /// <summary>Flag: true = worked, false = check Error. Example: true after delete.</summary>
    public bool IsSuccess { get; protected set; }

    /// <summary>Human reason when failed, empty when ok. Example: "developer not found".</summary>
    public string Error { get; protected set; }

    #endregion

    #region Constructors

    /// <summary>Tasks: store the outcome pair.</summary>
    /// <param name="isSuccess">Data type bool. Example: true.</param>
    /// <param name="error">Data type string. Example: "" on success.</param>
    protected Result(bool isSuccess, string error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: build a success.
    /// Called From: service delete/update paths.
    /// </summary>
    /// <returns>Result with IsSuccess true and empty Error.</returns>
    public static Result Ok() => new Result(true, string.Empty);

    /// <summary>
    /// Tasks: build a failure without throwing.
    /// Called From: service validation branches.
    /// Process logic: just wraps the message.
    /// </summary>
    /// <param name="error">Data type string, human reason. Example: "effort must be positive".</param>
    /// <returns>Result with IsSuccess false and Error set.</returns>
    public static Result Fail(string error) => new Result(false, error);

    #endregion
}

/// <summary>
/// Generic outcome carrying a payload. Overall tasks: same as Result
/// plus Value on success (default on failure).
/// </summary>
/// <typeparam name="T">Payload type. Example: PortalContribution, List-TeamGridRow.</typeparam>
public class Result<T> : Result
{
    #region Public Properties

    /// <summary>Payload when IsSuccess, default(T) otherwise. Example: the inserted contribution.</summary>
    public T? Value { get; private set; }

    #endregion

    #region Constructors

    /// <summary>Tasks: store outcome + payload together.</summary>
    /// <param name="isSuccess">Data type bool.</param>
    /// <param name="error">Data type string. Example: "quarter not found".</param>
    /// <param name="value">Data type T. Example: a PortalReview or null on fail.</param>
    private Result(bool isSuccess, string error, T? value) : base(isSuccess, error)
    {
        Value = value;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: wrap a good value.
    /// Called From: every service success return.
    /// </summary>
    /// <param name="value">Data type T, the thing that worked. Example: the new PortalContribution.</param>
    /// <returns>Successful Result-T holding value.</returns>
    public static Result<T> Ok(T value) => new Result<T>(true, string.Empty, value);

    /// <summary>
    /// Tasks: wrap an expected failure for value-returning calls.
    /// Called From: service guards (bad id, bad rating, locked quarter).
    /// </summary>
    /// <param name="error">Data type string. Example: "rating must be 1-5".</param>
    /// <returns>Failed Result-T with Value default.</returns>
    public static new Result<T> Fail(string error) => new Result<T>(false, error, default);

    #endregion
}
