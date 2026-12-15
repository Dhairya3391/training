// Module: ReviewRequest
// Purpose: validates review submission input.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;
using BasicApi.Models.POCO;

namespace BasicApi.Models.DTO;

/// <summary>Body accepted by POST /api/v1/reviews.</summary>
public sealed class ReviewRequest
{

    /// <summary>Who is being reviewed. 2-64 characters. Example: "sr".</summary>
    [Required, StringLength(64, MinimumLength = 2)]
    public string ToUser { get; init; } = "";

    /// <summary>Upward, Downward or Peer. Example: Upward.</summary>
    [Required]
    public ReviewDirection? Direction { get; init; }

    /// <summary>Score. Valid range: 1-5. Example: 4.</summary>
    [Range(1, 5)]
    public int Rating { get; init; }

    /// <summary>Optional comment. Maximum 1000 characters.</summary>
    [StringLength(1000)]
    public string? Comment { get; init; }

    /// <summary>Review window. Example: "Q3 FY27".</summary>
    [Required, StringLength(20)]
    public string Period { get; init; } = "";
}
