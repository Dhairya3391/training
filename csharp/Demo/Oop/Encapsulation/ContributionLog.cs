namespace AppraisalPortal.Training.Oop.Encapsulation;

/// <summary>
/// The point of encapsulation I think is not letting other code just set
/// Effort to whatever - the setter is private, so the only way to change
/// it after creating the object is through AdjustEffort() below, which
/// checks the value first. same rule as the <c>check (effort &gt;= 0)</c>
/// constraint on contribution.effort in mysql, just on the C# side too.
/// </summary>
public class ContributionLog
{
    #region Private Members

    private decimal _effort;

    #endregion

    #region Public Properties

    /// <summary>
    /// What kind of work this was, e.g. "Development", "Testing".
    /// </summary>
    public string WorkType { get; }

    /// <summary>
    /// The date the work happened.
    /// </summary>
    public DateOnly WorkDate { get; }

    /// <summary>
    /// Hours logged. Setter is private and validated - can't go negative,
    /// same rule mysql enforces with a CHECK constraint.
    /// </summary>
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

    #endregion

    #region Constructors

    /// <summary>
    /// Purpose: creates a contribution log entry, effort goes through the
    /// validated setter above.
    /// </summary>
    /// <param name="workType">what kind of work this was</param>
    /// <param name="effort">hours logged, must be >= 0</param>
    /// <param name="workDate">the date the work happened</param>
    public ContributionLog(string workType, decimal effort, DateOnly workDate)
    {
        WorkType = workType;
        Effort = effort;
        WorkDate = workDate;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Purpose: the only way to change effort after construction - goes
    /// through the Effort setter above, so the negative check still runs.
    /// </summary>
    /// <param name="delta">amount to add (or subtract, if negative) from the current effort</param>
    public void AdjustEffort(decimal delta) => Effort += delta;

    #endregion
}

/// <summary>
/// Runs the encapsulation demo and prints the result to the console.
/// </summary>
public static class EncapsulationDemo
{
    #region Public Methods

    /// <summary>
    /// Purpose: entry point for this topic's demo, called once from
    /// Program.cs. Not called from a GUI - console training demo only.
    /// </summary>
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

    #endregion
}
