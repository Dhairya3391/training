// Module: ContributionRequest
// Purpose: validates contribution creation input.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;
using BasicApi.Models.POCO;

namespace BasicApi.Models.DTO;

/// <summary>Body accepted by POST /api/v1/contributions.</summary>
public sealed class ContributionRequest
{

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
}
