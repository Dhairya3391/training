namespace BasicApi.Services;

// Two transient probes in one request get different IDs.
public sealed class TransientProbe
{
    public Guid Id { get; } = Guid.NewGuid();
}

// One instance per HTTP request.
public sealed class ScopedProbe
{
    public Guid Id { get; } = Guid.NewGuid();
}

// One instance for the process lifetime.
public sealed class SingletonProbe
{
    public Guid Id { get; } = Guid.NewGuid();
}
