// Module: JSON scan response DTO
// Purpose: token counts returned by the Utf8JsonReader probe.
// Description: output-only shape for GET/POST diagnostics/json/scan.
// Original Author: dhairya

namespace BasicApi.Models.DTO;

/// <summary>Counts returned by the Utf8JsonReader probe.</summary>
public sealed class JsonScanResponse
{
    public JsonScanResponse(int tokens, int properties, int arrays, int strings)
    {
        Tokens = tokens;
        Properties = properties;
        Arrays = arrays;
        Strings = strings;
    }

    public int Tokens { get; init; }
    public int Properties { get; init; }
    public int Arrays { get; init; }
    public int Strings { get; init; }
}
