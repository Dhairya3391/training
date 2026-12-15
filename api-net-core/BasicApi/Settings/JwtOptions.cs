// Module: JwtOptions
// Purpose: defines and validates JWT configuration.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;

namespace BasicApi.Settings;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = "";

    [Required]
    public string Audience { get; init; } = "";

    [Required, MinLength(32, ErrorMessage = "Jwt:Key must be at least 32 characters for HS256.")]
    public string Key { get; init; } = "";

    [Range(1, 1440)]
    public int ExpiryMinutes { get; init; } = 120;
}
