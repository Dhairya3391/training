// Module: LoginRequest
// Purpose: validates login credentials.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;

namespace BasicApi.Models.DTO;

/// <summary>Credentials accepted by POST /api/v1/auth/login.</summary>
public sealed class LoginRequest
{

    /// <summary>Demo user name. Possible values: jr, sr, tl, pl. Example: "tl".</summary>
    [Required, StringLength(50, MinimumLength = 2)]
    public string Username { get; init; } = "";

    /// <summary>Demo password. Example: "pass123".</summary>
    [Required, StringLength(100, MinimumLength = 4)]
    public string Password { get; init; } = "";
}
