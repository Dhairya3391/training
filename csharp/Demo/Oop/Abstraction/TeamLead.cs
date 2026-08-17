namespace AppraisalPortal.Training.Oop.Abstraction;

public class TeamLead(string name) : Employee(name)
{
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        // leads are judged on team rating alone, not personal effort hours.
        var eligible = averageRatingReceived >= 4.2;
        return $"{Name} (TeamLead): {(eligible ? "eligible" : "not eligible")} - needs a 4.2+ team rating.";
    }
}
