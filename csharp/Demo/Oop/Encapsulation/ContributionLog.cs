// Module: encapsulation demo
// Purpose: guard effort hours behind a validated setter only AdjustEffort uses
// Description: mirrors the non-negative CHECK the database puts on effort,
//   but enforced in C#.
// Original Author: dhairya
namespace AppraisalPortal.Training.Oop.Encapsulation;

/// <summary>
/// Encapsulation as I get it: don't let outside code set Effort freely.
/// The setter is private, so after construction the only route in is
/// AdjustEffort() below, which re-runs the same check. Same rule as the
/// check (effort &gt;= 0) constraint on contribution.effort in mysql.
/// </summary>
public class ContributionLog
{
    #region Private Members

    // Backing field for Effort. decimal hours, always >= 0,
    // e.g. 4.5m. Guarded by the private setter, never set directly.
    private decimal _effort;

    #endregion

    #region Public Properties

    /// <summary>
    /// Kind of work. Possible values: DB workType texts, e.g. 'Development'.
    /// Set once, read-only after.
    /// </summary>
    public string WorkType { get; }

    /// <summary>
    /// Date the work happened. Possible values: any calendar date,
    /// e.g. 2026-05-12. Decides the quarter on insert.
    /// </summary>
    public DateOnly WorkDate { get; }

    /// <summary>
    /// Hours logged. Possible values: any decimal >= 0, e.g. 4.5m.
    /// Setter is private and validated — can't go negative.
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
    /// Creates one log entry. Effort flows through the validated setter.
    /// </summary>
    /// <param name="workType">string, kind of work. Possible values: DB
    /// workType texts, e.g. 'Development'.</param>
    /// <param name="effort">decimal hours, must be >= 0, e.g. 4.5m.</param>
    /// <param name="workDate">DateOnly, when it happened,
    /// e.g. 2026-05-12.</param>
    public ContributionLog(string workType, decimal effort, DateOnly workDate)
    {
        WorkType = workType;
        Effort = effort;
        WorkDate = workDate;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Only way to change effort after construction. Called from
    /// EncapsulationDemo.Run. Process: adds delta via the Effort setter,
    /// so the negative check still runs.
    /// </summary>
    /// <param name="delta">decimal hours to add; negative subtracts.
    /// Possible values: any decimal that keeps the total >= 0,
    /// e.g. 1.5m or -10m (rejected).</param>
    public void AdjustEffort(decimal delta) => Effort += delta;

    #endregion
}

/// <summary>
/// Entry point for this topic. Shows a legal adjustment and one rejection.
/// </summary>
public static class EncapsulationDemo
{
    #region Public Methods

    /// <summary>
    /// Runs the topic. Called from Program.cs, once at startup.
    /// Process: logs 4.5h, adds 1.5h, then tries -10m to trip the guard.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Encapsulation");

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
