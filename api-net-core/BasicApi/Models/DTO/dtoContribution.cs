// Module: contribution DTO
// Purpose: the request shape the contribution endpoints accept.
// Description: no Id and no Quarter — the server assigns the id and derives
//   the quarter from WorkDate. Validated by ValidationEndpointFilter.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;
using BasicApi.Models.POCO;

namespace BasicApi.Models.DTO;

/// <summary>Body accepted by POST /api/v1/contributions.</summary>
public sealed class dtoContribution
{
    #region Public Properties

    /// <summary>Who did the work. 2-64 characters. Example: "ajay".</summary>
    [Required, StringLength(64, MinimumLength = 2)]
    public string Developer { get; init; } = "";

    /// <summary>Kind of work. Example: Testing.</summary>
    [Required]
    public ContributionType? Type { get; init; }

    /// <summary>Hours spent. Valid range: 0.5-24. Example: 2.0.</summary>
    [Range(typeof(decimal), "0.5", "24")]
    public decimal Effort { get; init; }

    /// <summary>Day the work happened. Example: "2026-06-10".</summary>
    [Required]
    public DateOnly? WorkDate { get; init; }

    /// <summary>Optional link to proof. Maximum 512 characters.</summary>
    [StringLength(512)]
    public string? EvidenceLink { get; init; }

    #endregion
}
