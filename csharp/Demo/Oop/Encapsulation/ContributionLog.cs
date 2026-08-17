namespace AppraisalPortal.Training.Oop.Encapsulation;

// the point of encapsulation I think is not letting other code just set
// Effort to whatever - the setter here is private, so the only way to
// change it after creating the object is through AdjustEffort() below,
// which checks the value first. same rule as the `check (effort >= 0)`
// constraint on contribution.effort in mysql, just on the C# side too
public class ContributionLog
{
    private decimal _effort;

    public string WorkType { get; }
    public DateOnly WorkDate { get; }

    public decimal Effort
    {
        get => _effort;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Effort cannot be negative.");
            _effort = value;
        }
    }

    public ContributionLog(string workType, decimal effort, DateOnly workDate)
    {
        WorkType = workType;
        Effort = effort;
        WorkDate = workDate;
    }

    // goes through the Effort setter above, so the negative check still runs
    public void AdjustEffort(decimal delta) => Effort += delta;
}

public static class EncapsulationDemo
{
    public static void Run()
    {
        Console.WriteLine("== Encapsulation ==");

        var log = new ContributionLog("Development", 4.5m, new DateOnly(2026, 5, 12));
        Console.WriteLine($"Initial effort: {log.Effort}h");

        log.AdjustEffort(1.5m);
        Console.WriteLine($"After adjustment: {log.Effort}h");

        try
        {
            log.AdjustEffort(-10m); // would drive effort negative
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Rejected: {ex.Message}");
        }

        Console.WriteLine();
    }
}
