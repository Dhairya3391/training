# C# Guide — one by one, with real-life uses

Portal: Developer Contribution & 360° Appraisal Portal.
Run the demo with: `dotnet run --project csharp/Demo`
Each heading below = one training topic = one `Run()` in `Program.cs`.

> Mac note: Visual Studio 2022 is Windows-only, so on this Mac the demo
> runs with the .NET SDK + VS Code (`dotnet run`). Same language, same
> code — VS 2022 on Windows would just add the GUI designer, IIS
> hosting, and Test Explorer around it.

## 0. Programming guideline & commenting

File header (module / purpose / author / run command), `#region`
blocks (Private Members / Public Properties / Constructors /
Public Methods / Private Methods), `///` doc comments on every public
member, enum named `enmEmployeeRole`. See any file in `Demo/`.

## 1. Visual Studio 2022 overview

Solution Explorer, editor, debugger (breakpoint + watch), NuGet,
Test Explorer. Real-life use: open `Demo.csproj` as the solution,
F5 to run the appraisal demo, breakpoint in `ToQuarter()` to watch
a work date become a quarter. On Mac this step is read-only —
VS Code + `dotnet` CLI instead.

## 2. History / .NET Framework overview

C# (2000) runs on .NET. Framework = Windows-only, one system-wide
version (WinForms, WPF, old ASP.NET). Modern .NET (Core) = cross
platform, side-by-side SDKs. Real-life use: `api-net-framework/`
targets Framework (Windows/IIS), `api-net-core/` and `csharp/Demo`
(`net10.0`) target modern .NET. Details in `NOTES.md`.

## 3. Scope & accessibility

`public` (anywhere), `private` (this class only), `protected`
(class + children), `internal` (this project only).
Real-life use: `_passwordHash` is private, `YearsOfExperience`
protected, `TeamName` internal, `Role` public.
Demo: `Demo/AccessModifiers/`.

## 4. Namespace & libraries

Namespaces prevent name clashes; `using` imports them.
Real-life use: every folder is a namespace segment, e.g.
`Oop/Abstraction` = `AppraisalPortal.Training.Oop.Abstraction`.
Demo: `Program.cs` itself (the `using` list at the top).

## 5. Enumerations

Fixed lists as types instead of magic strings.
Real-life use: the 6 employee roles — mirrors the `role` ENUM
column in MySQL, so `role.ToString()` is exactly the DB value.
Demo: `Demo/Enums/`.

## 6. DataTable

In-memory table with columns + rows; binds straight to a grid.
Real-life use: hold contributions returned from MySQL before
binding to the contributions grid.
Demo: `Demo/DataTables/DataTableDemo.cs`.

## 7. Date / String / Math

`DateTime` (quarter math), `string` (Trim/ToUpper), `Math`
(Round).
Real-life use: `2026-05-12` sits in `Q2`, tidy `"  ajay "`, round
`4.567` to `4.57` for the report.
Demo: `Demo/CoreHelpers/DateStringMathDemo.cs`.

## 8. File operations

`File.WriteAllText` / `ReadAllText` for small whole-file IO.
Real-life use: export the appraisal summary to a text file.
Demo: `Demo/CoreHelpers/FileOpsDemo.cs`.

## 9. Types — abstract / sealed / interface

`abstract` = must be inherited (Employee), `sealed` = cannot be
inherited (LockedReviewPeriod), `interface` = a contract
(INotifier with Email + Slack implementations).
Real-life use: every employee type shares bonus logic;
locked quarters can't be extended; notifiers are swappable.
Demo: `Demo/Oop/`.

## 10. Generics

One class/method working for any type: `Box<T>`,
`List<string>`, `Max<T>`.
Real-life use: contribution lists, reusable result wrappers.
Demo: `Demo/Advanced/GenericsDemo.cs`.

## 11. File system in depth

`Directory` + `Path` for folders; `File` for files.
Real-life use: ensure the evidence-upload folder exists before
saving a contribution's evidence file.
Demo: `Demo/Advanced/FileSystemDemo.cs`.

## 12. Serialization

Object ↔ text: JSON (`System.Text.Json`) for the API,
XML (`XmlSerializer`) for a legacy export.
Real-life use: API returns the contribution list as JSON.
Demo: `Demo/Advanced/SerializationDemo.cs`.

## 13. Base library

`StringBuilder` (build lines), `Convert` (parse ids),
`TimeSpan` (days left in quarter).
Real-life use: report lines, query-string ids, quarter countdown.
Demo: `Demo/Advanced/BaseLibraryDemo.cs`.

## 14. Lambda expressions

Inline throwaway functions: `(a, b) => a + b`,
`e => e >= 3.0m`.
Real-life use: quick filters before summing effort.
Demo: `Demo/Advanced/LambdaDemo.cs`.

## 15. Extension methods

Add methods to existing types via `this` on the first param.
Real-life use: `"  ajay ".ToDisplayName()` gives `"Ajay"`
everywhere names are shown.
Demo: `Demo/Advanced/ExtensionMethodsDemo.cs`.

## 16. LINQ

Query lists/tables: `GroupBy` + `Sum`, `Where` + `Select`.
Real-life use: total effort per developer per quarter; also
works over a DataTable via `AsEnumerable()`.
Demo: `Demo/Advanced/LinqDemo.cs`.

## 17. ORM overview

An ORM (EF Core / Dapper) maps rows to objects so you write
`db.Contributions.Where(...)` instead of readers by hand.
Real-life use: contribution CRUD without manual SQL mapping.
Demo: `Demo/Advanced/OrmDemo.cs` (list stands in for the table).

## 18. Security

Hash passwords (SHA256), never store plain text; verify by
comparing hashes.
Real-life use: `appUser.passwordHash` at login.
Demo: `Demo/Advanced/SecurityDemo.cs`.

## 19. Dynamic type

`dynamic` skips compile-time checks — handy for loose JSON,
dangerous because typos fail only at runtime.
Real-life use: a review payload whose shape varies.
Demo: `Demo/Advanced/DynamicDemo.cs`.

## 20. Database with C#

CRUD: INSERT / SELECT / UPDATE / DELETE.
Real-life use: contribution CRUD against MySQL.
Demo: `Demo/Advanced/DatabaseDemo.cs` runs on a list shaped
like the table; `RealCrudSql()` shows the real ADO.NET code
(not executed — needs a live server).

## 21. Complete demo (TEST)

Ties it together: typed role (enum), then the quarter from the work date
(pure function `ToQuarter`), then per-developer totals (LINQ),
then JSON export.
Demo: `Demo/CompleteDemo/CompleteDemo.cs`. Links to the
project checklist at the bottom of `TODO.md`.

## 22. Role permissions (reconciler feedback)

Capabilities live in data (`appRole`, `permission`,
`appRolePermission` in MySQL), and the app checks
`HasPermission(role, code)` before sensitive actions like
locking a period. Real-life use: TeamLead cannot lock a
period, ProjectLead can — decided by table rows, not code.
Demo: `Demo/Advanced/RolePermissionDemo.cs` (in-memory mirror
of the table for offline runs; the live check is the EXISTS
query in `mysql/scripts/role_permission.sql`).
