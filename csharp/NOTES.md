# Notes — .NET Framework vs .NET Core (10/08)

Quick notes before the actual code in `Demo/`, mostly just so I remember the
difference next time someone asks "wait which one are we using where".

## .NET Framework

- Windows only, one version installed system-wide at a time.
- Older, full class library (WinForms, WPF, ASP.NET Web Forms).
- `api-net-framework/` in this repo is the one targeting this - it's the
  Windows/IIS-hosted API layer.

## .NET Core / modern .NET

- Cross platform, and you can have multiple SDK versions installed side by
  side (`dotnet --list-sdks` shows what's on this machine).
- Faster releases, this is what `api-net-core/` targets, and also what
  `csharp/Demo` itself will be built against (`net10.0` — checked with
  `dotnet --list-runtimes`, that's what's already installed here).
