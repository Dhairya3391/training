// Module: request info response DTO
// Purpose: the request as the endpoint sees it.
// Description: output-only shape for GET diagnostics/request.
// Original Author: dhairya

namespace BasicApi.Models.DTO;


public sealed class RequestInfo
{
    public RequestInfo(
        string method,
        string path,
        int headerCount,
        string traceId,
        bool authenticated,
        string environment)
    {
        Method = method;
        Path = path;
        HeaderCount = headerCount;
        TraceId = traceId;
        Authenticated = authenticated;
        Environment = environment;
    }

    public string Method { get; init; }
    public string Path { get; init; }
    public int HeaderCount { get; init; }
    public string TraceId { get; init; }
    public bool Authenticated { get; init; }
    public string Environment { get; init; }
}
