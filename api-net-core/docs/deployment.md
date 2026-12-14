# Runtime, performance and publishing

This file covers the theoretical publish/runtime part of the module. The demo
runs on the normal JIT locally; nothing here is required for `dotnet run`.

- [1. Runtime knobs](#1-runtime-knobs)
- [2. Trimming, ReadyToRun and NativeAOT](#2-trimming-readytorun-and-nativeaot)
- [3. Benchmarks and profiling](#3-benchmarks-and-profiling)
- [4. Publish to Linux + systemd](#4-publish-to-linux--systemd)
- [5. nginx reverse proxy](#5-nginx-reverse-proxy)
- [6. Publish to IIS](#6-publish-to-iis)
- [7. Production configuration checklist](#7-production-configuration-checklist)

## 1. Runtime knobs

.NET 8+ enables **tiered compilation** and **dynamic PGO** by default. Keep them
unless profiling proves otherwise:

```bash
# Disable only for a controlled comparison, not in production
DOTNET_TieredPGO=0 dotnet run
```

Useful environment variables:

| Variable | Effect |
| --- | --- |
| `DOTNET_TieredPGO` | dynamic profile-guided optimization |
| `DOTNET_ReadyToRun` | use precompiled R2R code when present |
| `DOTNET_gcServer` | server GC (throughput) vs workstation GC |
| `DOTNET_GCHeapHardLimit` | cap the GC heap in containers |

In containers, set a memory limit and let the runtime size the heap from the
cgroup; do not hard-code a large heap.

## 2. Trimming, ReadyToRun and NativeAOT

These are **publish-time** choices, not runtime flags.

### ReadyToRun (R2R)

Precompiles IL to native code while keeping the IL. Faster startup, larger
output, still JIT-compiles some paths.

```bash
dotnet publish api-net-core/BasicApi/BasicApi.csproj \
  -c Release -r linux-x64 --self-contained true \
  -p:PublishReadyToRun=true -o ./publish/r2r
```

### Trimming

Removes unused IL and metadata.

```bash
# Partial: keeps compatibility, smaller than untrimmed
dotnet publish api-net-core/BasicApi/BasicApi.csproj \
  -c Release -r linux-x64 --self-contained true \
  -p:PublishTrimmed=true -o ./publish/trimmed

# Full: smallest, but the app must be trim-clean
dotnet publish api-net-core/BasicApi/BasicApi.csproj \
  -c Release -r linux-x64 --self-contained true \
  -p:PublishTrimmed=true -p:TrimMode=full -o ./publish/trimmed-full
```

Watch the `IL2xxx`/`IL3xxx` warnings. Reflection, dynamic type loading and some
serializers are the usual failures.

### NativeAOT

No JIT at runtime; the app is compiled to a native executable. Fast startup and
low memory, but:

- build time and publish size go up;
- only a subset of libraries are AOT-compatible;
- source-generated JSON is required, but this demo serializes by reflection;
- MVC controllers, JWT validation and OpenAPI may still use reflection, so
  verify warnings and test the published binary.

```bash
dotnet publish api-net-core/BasicApi/BasicApi.csproj \
  -c Release -r linux-x64 -p:PublishAot=true -o ./publish/aot
```

This demo is **not** fully AOT-clean:

- JSON is reflection-based, so every contract type would need
  `[JsonSerializable]` metadata first;
- `Response.Data` is `object?` and MVC/JWT/OpenAPI have reflection paths;
- `System.Text.Json` reflection is explicitly kept enabled in the csproj
  (`JsonSerializerIsReflectionEnabledByDefault=true`) so the demo is easy to
  run.

For a real AOT API, use typed `Results<T>`/typed response generics, remove the
reflection fallback once the warning list is empty, and test the published
binary, not just `dotnet run`.

## 3. Benchmarks and profiling

Do not benchmark with `Stopwatch` inside the request path. Use BenchmarkDotNet
in a separate console project, Release mode, and a warm-up:

```bash
dotnet new console -n BasicApi.Benchmarks
cd BasicApi.Benchmarks
dotnet add package BenchmarkDotNet
```

```csharp
[MemoryDiagnoser]
public class JsonBenchmarks
{
    private readonly Contribution _contribution = new(
        1, "ajay", ContributionType.Development, 2.5m,
        new DateOnly(2026, 5, 12), "Q1 FY27", null);

    [Benchmark(Baseline = true)]
    public string Serialize() => JsonSerializer.Serialize(_contribution);
}
```

```bash
dotnet run -c Release
```

For the running app:

```bash
dotnet-counters monitor -n BasicApi --counters Microsoft.AspNetCore.Hosting
dotnet-trace collect -n BasicApi --duration 00:00:20
```

Load-test with `wrk` or `bombardier` against the published build:

```bash
bombardier -c 50 -n 5000 http://127.0.0.1:5000/health
```

Look at p95/p99 latency, allocations/request and GC pauses, not just average
requests/second.

## 4. Publish to Linux + systemd

```bash
dotnet publish api-net-core/BasicApi/BasicApi.csproj \
  -c Release -r linux-x64 --self-contained true -o ./publish/linux

scp -r ./publish/linux user@server:/srv/basicapi
```

Run under systemd:

```ini
[Unit]
Description=BasicApi (.NET 10)
After=network.target

[Service]
WorkingDirectory=/srv/basicapi
ExecStart=/srv/basicapi/BasicApi
Restart=always
RestartSec=5
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://127.0.0.1:5000
Environment=Jwt__Key=replace-with-a-strong-production-secret-32-chars
Environment=ConnectionStrings__Portal=Server=127.0.0.1;Port=3306;Database=appraisal_portal_demo;User ID=appraisal;Password=CHANGE_ME;SslMode=Preferred

[Install]
WantedBy=multi-user.target
```

```bash
sudo systemctl daemon-reload
sudo systemctl enable --now basicapi
sudo systemctl status basicapi
journalctl -u basicapi -f
```

Notes:

- `ExecStart` points at the published executable; do not run `dotnet run` in
  production.
- The app listens on loopback only; nginx terminates TLS and proxies to it.
- Keep MySQL on the same private network or loopback, not the public internet.
- `/health` is the service probe.

## 5. nginx reverse proxy

```nginx
upstream basicapi {
    server 127.0.0.1:5000;
    keepalive 32;
}

server {
    listen 80;
    server_name api.example.com;
    return 301 https://$host$request_uri;
}

server {
    listen 443 ssl http2;
    server_name api.example.com;

    ssl_certificate     /etc/letsencrypt/live/api.example.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.example.com/privkey.pem;

    client_max_body_size 10m;

    location / {
        proxy_pass         http://basicapi;
        proxy_http_version 1.1;
        proxy_set_header   Connection "";
        proxy_set_header   Host              $host;
        proxy_set_header   X-Real-IP         $remote_addr;
        proxy_set_header   X-Forwarded-For   $proxy_add_x_forwarded_for;
        proxy_set_header   X-Forwarded-Proto $scheme;
        proxy_read_timeout 60s;
    }

    location = /health {
        proxy_pass http://basicapi/health;
        access_log off;
    }
}
```

For ASP.NET Core behind a proxy, forward the scheme/host headers and (if needed)
configure forwarded headers in the app. The demo uses HTTPS redirection, so make
sure `X-Forwarded-Proto` is set by nginx, or terminate TLS at nginx and remove
the app-level HTTPS redirect for that deployment.

Enable gzip/brotli for JSON if the proxy does not already, and set
`Cache-Control` only for endpoints that are safe to cache. The demo doesn't add
response caching.

## 6. Publish to IIS

1. Install the **.NET 10 Hosting Bundle** on the Windows server (it installs
   the ASP.NET Core Module v2). Restart IIS after installing.
2. Publish:

   ```powershell
   dotnet publish api-net-core/BasicApi/BasicApi.csproj -c Release -o .\publish\iis
   ```

3. Create an IIS site pointing at `.\publish\iis`.
4. Set the application pool to **No Managed Code**. IIS only proxies; the app
   runs on the .NET 10 runtime.
5. The publish output contains `web.config` with `AspNetCoreModuleV2`. Keep it.
6. Set environment variables on the site/app pool (or machine):
   - `ASPNETCORE_ENVIRONMENT=Production`
   - `Jwt__Key=<strong secret>`
   - `ConnectionStrings__Portal=<production connection string>`
7. Give the app pool identity read/execute on the publish folder and remove
   write permissions unless the app needs them.
8. Browse `/health`; in Development also check `/openapi/v1.json` and
   `/scalar/v1`.

IIS request limits: the demo's `RequestSizeLimit(64_000)` on the JSON scan
endpoint is application-level; IIS also has `maxAllowedContentLength` and
`maxRequestLength` for the whole site.

## 7. Production configuration checklist

- [ ] `ASPNETCORE_ENVIRONMENT=Production`
- [ ] `Jwt__Key` from a secret store, at least 32 characters, never committed
- [ ] `ConnectionStrings__Portal` points at the production database
- [ ] MySQL user is least-privilege (no `GRANT ALL` in production)
- [ ] HTTPS terminated at nginx/IIS; HSTS enabled
- [ ] `/health` wired into the load balancer
- [ ] JSON console logs shipped to a collector
- [ ] rate limits sized for the real traffic, not the demo's 10/min
- [ ] backups for the database; the app only creates tables, not backups
- [ ] test the published build, not just `dotnet run`
- [ ] if using AOT/trimming, resolve every publish warning and smoke-test
