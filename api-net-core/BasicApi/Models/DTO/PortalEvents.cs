// Module: polymorphic JSON events
// Purpose: one stream where contribution and review events share a base type.
// Description: System.Text.Json writes a "kind" discriminator thanks to
//   JsonPolymorphic / JsonDerivedType. Plain classes, matching the model rule.
// Original Author: dhairya

using System.Text.Json.Serialization;

namespace BasicApi.Models.DTO;

/// <summary>Base event for the diagnostics feed. The discriminator is 'kind'.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(ContributionEvent), "contribution")]
[JsonDerivedType(typeof(ReviewEvent), "review")]
public abstract class PortalEvent
{
    protected PortalEvent(DateOnly occurredOn)
    {
        OccurredOn = occurredOn;
    }

    public DateOnly OccurredOn { get; init; }
}

/// <summary>A contribution was logged. Example: contribution 2, ajay, 1.0h.</summary>
public sealed class ContributionEvent : PortalEvent
{
    public ContributionEvent(int contributionId, string developer, decimal effort, DateOnly occurredOn)
        : base(occurredOn)
    {
        ContributionId = contributionId;
        Developer = developer;
        Effort = effort;
    }

    public int ContributionId { get; init; }
    public string Developer { get; init; }
    public decimal Effort { get; init; }
}

/// <summary>A review was submitted. Example: review 1, jr -> sr, rating 4.</summary>
public sealed class ReviewEvent : PortalEvent
{
    public ReviewEvent(int reviewId, string fromUser, string toUser, int rating, DateOnly occurredOn)
        : base(occurredOn)
    {
        ReviewId = reviewId;
        FromUser = fromUser;
        ToUser = toUser;
        Rating = rating;
    }

    public int ReviewId { get; init; }
    public string FromUser { get; init; }
    public string ToUser { get; init; }
    public int Rating { get; init; }
}
