// Module: review model
// Purpose: One review row. Direction is upward, downward or peer.
// Description: Response shape from the minimal API; reviewer comes from the token.
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public sealed class Review
{
    public Review(
        int id,
        string fromUser,
        string toUser,
        ReviewDirection direction,
        int rating,
        string? comment,
        string period)
    {
        Id = id;
        FromUser = fromUser;
        ToUser = toUser;
        Direction = direction;
        Rating = rating;
        Comment = comment;
        Period = period;
    }

    public int Id { get; init; }
    public string FromUser { get; init; }
    public string ToUser { get; init; }
    public ReviewDirection Direction { get; init; }
    public int Rating { get; init; }
    public string? Comment { get; init; }
    public string Period { get; init; }
}
