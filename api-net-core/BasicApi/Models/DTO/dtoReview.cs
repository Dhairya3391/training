// Module: review DTO
// Purpose: the request shape the review endpoint accepts.
// Description: ToUser only — the reviewer comes from the JWT, never from the
//   body, so a client cannot write a review as someone else.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;
using BasicApi.Models.POCO;

namespace BasicApi.Models.DTO;

/// <summary>Body accepted by POST /api/v1/reviews.</summary>
public sealed class dtoReview
{
    #region Public Properties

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

    /// <summary>Review window. Example: "Q1 FY27".</summary>
    [Required, StringLength(20)]
    public string Period { get; init; } = "";

    #endregion
}
