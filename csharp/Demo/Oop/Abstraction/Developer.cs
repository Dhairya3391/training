namespace AppraisalPortal.Training.Oop.Abstraction;

public class Developer(string name) : Employee(name)
{
    public override string DescribeBonusEligibility(decimal totalEffortLogged, double averageRatingReceived)
    {
        var eligible = totalEffortLogged >= 20 && averageRatingReceived >= 4.0;
        return $"{Name} (Developer): {(eligible ? "eligible" : "not eligible")} - needs 20h effort and a 4.0+ rating.";
    }
}
