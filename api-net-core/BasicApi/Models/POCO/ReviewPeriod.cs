// Module: review period model
// Purpose: A review window, e.g. Q4 FY26 (locked) or Q1 FY27 (open).
// Description: The locked flag drives the 409 in LockedPeriodEndpointFilter.
// Original Author: dhairya

namespace BasicApi.Models.POCO;

public sealed class ReviewPeriod
{
    public ReviewPeriod(string label, DateOnly startDate, DateOnly endDate, bool isLocked)
    {
        Label = label;
        StartDate = startDate;
        EndDate = endDate;
        IsLocked = isLocked;
    }

    public string Label { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public bool IsLocked { get; init; }
}
