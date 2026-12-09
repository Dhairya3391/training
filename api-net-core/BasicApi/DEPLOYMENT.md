# Runtime, performance and publishing

## AOT and trimming (publish-time only)

The demo runs on the normal JIT. To try the AOT path:

```bash
# Trimmed, self-contained Linux build
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishTrimmed=true

# NativeAOT: no JIT, smaller startup, slower builds
dotnet publish -c Release -r linux-x64 -p:PublishAot=true
```

- Trimming removes unused IL. `TrimMode=partial` keeps compatibility; `full` is
  smaller but needs a trim-clean app.
- The JSON source generator in `Json/PortalJsonContext.cs` already removes most
  reflection for the portal types. Problem-details responses still use the
  reflection fallback, so full AOT needs those covered too.
- JWT validation and OpenAPI use reflection; verify warnings from
  `dotnet publish` before shipping AOT.

## PGO (on by default)

Tiered compilation and dynamic PGO are default on .NET 8+. Keep them unless you
have a reason not to. ReadyToRun only precompiles code:

```bash
dotnet publish -c Release -r linux-x64 -p:PublishReadyToRun=true
```

## Benchmarks

Do not benchmark with `Stopwatch` inside the app. Use BenchmarkDotNet in a
separate console project and run it in Release:

```bash
dotnet new console -n BasicApi.Benchmarks
cd BasicApi.Benchmarks
dotnet add package BenchmarkDotNet
dotnet run -c Release
```

Measure the running app with `dotnet-counters` (CPU, allocations, GC) and
`dotnet-trace` for hot paths. Load-test with `wrk` or `bombardier`.

## Publish to Linux

```bash
dotnet publish -c Release -r linux-x64 --self-contained true -o ./publish
scp -r ./publish user@server:/srv/basicapi
```

Run it as a systemd service:

```ini
[Unit]
Description=BasicApi
After=network.target

[Service]
WorkingDirectory=/srv/basicapi
ExecStart=/srv/basicapi/BasicApi
Restart=always
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://127.0.0.1:5000
# Jwt__Key must come from the environment, not appsettings.json
Environment=Jwt__Key=replace-with-a-strong-production-secret-32-chars

[Install]
WantedBy=multi-user.target
```

Put nginx or IIS in front for TLS.

## Publish to IIS

1. Install the .NET 10 Hosting Bundle on the server.
2. `dotnet publish -c Release -o ./publish`
3. Create an IIS site pointing at `./publish`, app pool = **No Managed Code**.
4. The web.config generated on publish uses `AspNetCoreModuleV2`.
5. Set `ASPNETCORE_ENVIRONMENT=Production` and `Jwt__Key` as environment
   variables on the site or machine.
