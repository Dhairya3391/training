// Module: contribution type enum
// Purpose: the kind of work a contribution row records.
// Description: Serialized as a string by JsonStringEnumConverter, e.g. "Testing".
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public enum ContributionType
{
    Development,
    Testing,
    CodeReview,
    Documentation,
    Research,
    Other
}
