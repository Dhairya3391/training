namespace BasicApi.Services;

/// <summary>
/// Process-wide counter for the lifetime probes. Incremental ids, no GUIDs:
/// the probe only needs to prove that two instances are different.
/// </summary>
internal static class LifetimeSequence
{
    private static int _value;

    public static int Next() => Interlocked.Increment(ref _value);
}

// Two transient probes in one request get different IDs.
public sealed class TransientProbe
{
    public int Id { get; } = LifetimeSequence.Next();
}

// One instance per HTTP request.
public sealed class ScopedProbe
{
    public int Id { get; } = LifetimeSequence.Next();
}

// One instance for the process lifetime.
public sealed class SingletonProbe
{
    public int Id { get; } = LifetimeSequence.Next();
}
