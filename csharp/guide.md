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

## 6. DataTable & DataView

- **DataTable**: in-memory relational table with typed columns,
  primary key constraints, auto-increment, and row-state change tracking
  (`Detached` -> `Added` -> `Unchanged` -> `Modified` -> `Deleted`).
- **DataView**: customizable, dynamic view over a `DataTable` for
  client-side sorting (`Sort`), filtering (`RowFilter`), binary
  searching (`Find`), and distinct exports (`ToTable(distinct: true, ...)`).
Real-life use: DataTable holds raw contribution rows fetched from MySQL;
DataView powers the portal UI grid with header-click sorting and
quarter/effort filters without hitting the database again.
Demo: `Demo/DataTables/DataTableDemo.cs` and `Demo/DataTables/DataViewDemo.cs`.

### Reconciliation / viva talking points:
- *DataTable vs DataView?* DataTable stores data rows and schema; DataView
  is a lightweight bindable window for filtering/sorting without copying data.
- *Delete() vs Remove()?* `row.Delete()` marks `RowState = Deleted` so a
  DataAdapter can emit SQL `DELETE`. `table.Rows.Remove()` purges the row
  from memory immediately with no delete trail.
- *What does AcceptChanges() do?* Resets row states to `Unchanged` and
  commits deletions into the baseline collection.
- *How does UI grid binding work?* Grids bind to `DataView` (or `DefaultView`);
  edits via `DataRowView` synchronize two-way with the underlying `DataTable`.
## 7. Date / String / Math

`DateTime` (quarter math), `string` (Trim/ToUpper), `Math`
(Round).
Real-life use: `2026-05-12` sits in `Q2`, tidy `"  ajay "`, round
`4.567` to `4.57` for the report.
Demo: `Demo/CoreHelpers/DateStringMathDemo.cs`.

## 8. File operations (File, StreamReader, StreamWriter)

Static `File` helpers plus buffered character streams.
- `File.WriteAllText` / `ReadAllText`: quick full-file IO for small files.
- `StreamWriter`: buffered text stream for writing files line-by-line without loading everything into memory.
- `StreamReader`: buffered reader using `ReadLine()` in a `while (!reader.EndOfStream)` loop.
Real-life use: export multi-line appraisal reports to disk and read them back line-by-line for audits.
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

## 11. File system & Streams in depth (FileStream, BinaryReader/Writer, MemoryStream)

Low-level byte streams, binary serialization, in-memory streams, and folder management:
- `Directory` + `Path`: folder creation, listing, checking existence, and path joining.
- `FileStream`: raw byte-level streaming with `FileMode` (Create/Open), `FileAccess` (Read/Write), `FileShare`, and `Seek()`.
- `BinaryWriter` / `BinaryReader`: writing and reading typed primitive values (`int`, `string`, `decimal`, `bool`) in native binary format without text parsing overhead.
- `MemoryStream`: in-memory byte buffer backed by RAM, used for buffering uploads before disk I/O.
- `FileInfo`: object-oriented file metadata (length, extension, creation time).
Real-life use: ensure evidence-upload folders exist, buffer uploaded evidence in RAM (`MemoryStream`), write raw file signatures and seek to verify them (`FileStream`), and store compact binary metadata records (`BinaryWriter`).
Demo: `Demo/Advanced/FileSystemDemo.cs` and `Demo/Advanced/FileStreamDemo.cs`.

### Reconciliation / viva talking points:
- *FileStream vs StreamReader/StreamWriter?* `FileStream` reads/writes raw **bytes** (`byte[]`) at the OS handle level. `StreamWriter`/`StreamReader` wrap a stream to read/write **characters/strings** using text encodings (UTF-8).
- *StreamWriter vs BinaryWriter?* `StreamWriter` writes human-readable formatted text (e.g. `"101"` as 3 characters). `BinaryWriter` writes binary data directly in primitive binary representation (e.g. `101` as 4 raw bytes).
- *What is MemoryStream and when is it used?* A stream backed by a byte array in RAM rather than a physical file on disk. Used for temporary buffering, image/PDF processing, encryption, and unit testing without disk I/O.
- *Why is the `using` statement mandatory for streams?* Streams encapsulate unmanaged operating system file handles. If not disposed, files remain locked, unwritten buffers are not flushed, and memory leaks occur. `using` guarantees deterministic disposal (`Dispose()`).
- *File (static) vs FileInfo (instance)?* `File` provides static helper methods with a security check on every call. `FileInfo` provides an object instance with cached metadata (`Length`, `Extension`, `Attributes`), ideal when performing multiple operations on the same file.
- *What does Seek() do?* Moves the stream read/write cursor to a specific byte offset relative to `SeekOrigin.Begin`, `SeekOrigin.Current`, or `SeekOrigin.End`.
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
