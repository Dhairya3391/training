// Module: API response wrapper
// Purpose: one body shape for every CLCategoryController result.
// Description: IsError decides success/failure, Message is the human text,
//   Data carries the POCO or a list of validation errors.
// Original Author: dhairya

namespace BasicApi.Helpers;

/// <summary>
/// Controller envelope. Kept deliberately small: status codes still come from
/// HTTP, this type only makes the body predictable for the client.
/// </summary>
public sealed class Response
{
    #region Public Properties

    /// <summary>True when the operation failed. Example: false on a successful list.</summary>
    public bool IsError { get; init; }

    /// <summary>Short human-readable result. Example: "2 categories.".</summary>
    public string Message { get; init; } = "";

    /// <summary>Category, List&lt;Category&gt; or validation messages. Null when there is nothing to return.</summary>
    public object? Data { get; init; }

    #endregion

    #region Constructors

    /// <summary>Creates a success body.</summary>
    /// <param name="data">Payload, e.g. lstCategory.</param>
    /// <param name="message">Short result text, e.g. "Category saved.".</param>
    public static Response Ok(object? data = null, string message = "OK") =>
        new() { IsError = false, Message = message, Data = data };

    /// <summary>Creates a failure body.</summary>
    /// <param name="message">Short reason, e.g. "Category name already exists.".</param>
    /// <param name="data">Optional details, e.g. List&lt;string&gt; validation errors.</param>
    public static Response Fail(string message, object? data = null) =>
        new() { IsError = true, Message = message, Data = data };

    #endregion
}
