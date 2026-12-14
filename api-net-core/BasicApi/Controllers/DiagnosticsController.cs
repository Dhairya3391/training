// Module: diagnostics controller
// Purpose: hands-on endpoints for DI lifetimes and System.Text.Json.
// Description: lifetimes proves the three service lifetimes; json/* shows
//   polymorphic serialization, Utf8JsonWriter streaming and Utf8JsonReader
//   parsing. Anonymous because these are training probes, not portal data.
// Original Author: dhairya

using System.Text.Json;
using BasicApi.Models.DTO;
using BasicApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BasicApi.Controllers;

/// <summary>Training probes. Everything here is safe to call without a token.</summary>
[ApiController]
[Route("api/v1/diagnostics")]
[AllowAnonymous]
public sealed class DiagnosticsController(
    TransientProbe first,
    TransientProbe second,
    ScopedProbe scoped,
    SingletonProbe singleton,
    IHostEnvironment environment) : ControllerBase
{
    #region Public Methods

    /// <summary>
    /// GET /api/v1/diagnostics/request — the request as the endpoint sees it:
    /// method, path, header count, trace/correlation id and environment.
    /// </summary>
    [HttpGet("request")]
    public ActionResult<RequestInfo> RequestInfo() =>
        Ok(new RequestInfo(
            Request.Method,
            Request.Path.Value ?? "/",
            Request.Headers.Count,
            HttpContext.TraceIdentifier,
            User.Identity?.IsAuthenticated ?? false,
            environment.EnvironmentName));

    /// <summary>
    /// GET /api/v1/diagnostics/lifetimes — call twice: scoped changes per
    /// request, singleton does not, and the two transient ids differ.
    /// </summary>
    [HttpGet("lifetimes")]
    public ActionResult<LifetimeResponse> Lifetimes() =>
        Ok(new LifetimeResponse(new[] { first.Id, second.Id }, scoped.Id, singleton.Id));

    /// <summary>
    /// GET /api/v1/diagnostics/events — polymorphism: one list, two shapes,
    /// discriminated by "kind".
    /// </summary>
    [HttpGet("events")]
    public ActionResult<List<PortalEvent>> Events() =>
        Ok(new List<PortalEvent>
        {
            new ContributionEvent(2, "ajay", 1.0m, new DateOnly(2026, 6, 3)),
            new ReviewEvent(1, "jr", "sr", 4, new DateOnly(2026, 6, 30))
        });

    /// <summary>
    /// GET /api/v1/diagnostics/json/stream — writes JSON straight to the
    /// response body with Utf8JsonWriter (no intermediate DTO allocation).
    /// </summary>
    [HttpGet("json/stream")]
    public async Task StreamJson(CancellationToken cancellationToken)
    {
        Response.ContentType = "application/json; charset=utf-8";

        await using var writer = new Utf8JsonWriter(Response.Body);
        writer.WriteStartObject();
        writer.WriteString("environment", HttpContext.RequestServices
            .GetRequiredService<IHostEnvironment>().EnvironmentName);
        writer.WriteString("writtenWith", "Utf8JsonWriter");
        writer.WriteStartArray("rows");
        writer.WriteStartObject();
        writer.WriteNumber("id", 1);
        writer.WriteString("developer", "ajay");
        writer.WriteNumber("effort", 2.5m);
        writer.WriteEndObject();
        writer.WriteStartObject();
        writer.WriteNumber("id", 2);
        writer.WriteString("developer", "ajay");
        writer.WriteNumber("effort", 1.0m);
        writer.WriteEndObject();
        writer.WriteEndArray();
        writer.WriteEndObject();

        await writer.FlushAsync(cancellationToken);
    }

    /// <summary>
    /// POST /api/v1/diagnostics/json/scan — reads the raw body with
    /// Utf8JsonReader and counts tokens/properties without deserializing.
    /// Send any JSON object or array, e.g. {"developer":"ajay","effort":2.5}.
    /// </summary>
    [HttpPost("json/scan")]
    [RequestSizeLimit(64_000)]
    public async Task<ActionResult<JsonScanResponse>> ScanJson(CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await Request.Body.CopyToAsync(buffer, cancellationToken);

        var reader = new Utf8JsonReader(buffer.ToArray());
        var tokens = 0;
        var properties = 0;
        var arrays = 0;
        var strings = 0;

        try
        {
            while (reader.Read())
            {
                tokens++;
                switch (reader.TokenType)
                {
                    case JsonTokenType.PropertyName:
                        properties++;
                        break;
                    case JsonTokenType.StartArray:
                        arrays++;
                        break;
                    case JsonTokenType.String:
                        strings++;
                        break;
                }
            }
        }
        catch (JsonException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid JSON",
                detail: exception.Message);
        }

        return Ok(new JsonScanResponse(tokens, properties, arrays, strings));
    }

    #endregion
}
