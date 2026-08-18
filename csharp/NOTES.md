# Notes — .NET Framework vs .NET Core, C# overview (10/08-11/08)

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
  `csharp/Demo` itself is built against (`net10.0` — checked with
  `dotnet --list-runtimes`, that's what was already installed here).

## C#, quick orientation

- Same language either way, just compiled/run differently depending on
  which of the two above it's targeting.
- Newer syntax I used in `Demo/` that I hadn't seen before: primary
  constructors (`Developer(string name) : Employee(name)` right on the
  class line instead of writing out a constructor body), collection
  expressions (`[new Developer(...), new TeamLead(...)]`), `init`-only
  properties, and top-level statements in `Program.cs` (no `Main` method,
  the file just runs top to bottom).

## Why this matters for the project

`project/scope.md` lists both a `.net framework api` and a
`.net core minimal api` in the stack, so at some point there'll be two
separate API projects and code written for one won't just run in the other.
