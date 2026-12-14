// Module: login DTO
// Purpose: the request shape the login endpoint accepts.
// Description: username/password only; validated before a token is issued.
//   The response shape is LoginResponse.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;

namespace BasicApi.Models.DTO;

/// <summary>Credentials accepted by POST /api/v1/auth/login.</summary>
public sealed class dtoLogin
{
    #region Public Properties

    /// <summary>Demo user name. Possible values: jr, sr, tl, pl. Example: "tl".</summary>
    [Required, StringLength(50, MinimumLength = 2)]
    public string Username { get; init; } = "";

    /// <summary>Demo password. Example: "pass123".</summary>
    [Required, StringLength(100, MinimumLength = 4)]
    public string Password { get; init; } = "";

    #endregion
}
