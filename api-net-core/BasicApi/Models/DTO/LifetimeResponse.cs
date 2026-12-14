// Module: DI lifetime model
// Purpose: Ids returned by the DI lifetime probe.
// Description: Two transient ids, one scoped id and one singleton id per request.
// Original Author: dhairya

namespace BasicApi.Models.DTO;

public sealed class LifetimeResponse
{
    public LifetimeResponse(int[] transient, int scoped, int singleton)
    {
        Transient = transient;
        Scoped = scoped;
        Singleton = singleton;
    }

    public int[] Transient { get; init; }
    public int Scoped { get; init; }
    public int Singleton { get; init; }
}
