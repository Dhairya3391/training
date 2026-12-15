// Module: ReviewPeriod
// Purpose: represents a review window and its lock state.
// Description: part of the appraisal portal API.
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
