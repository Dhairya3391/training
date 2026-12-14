// Module: review direction enum
// Purpose: Whether a review goes up, down or sideways.
// Description: Upward = report to lead, Downward = lead to report, Peer = same level.
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public enum ReviewDirection
{
    Upward,
    Downward,
    Peer
}
