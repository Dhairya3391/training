# C# — Training TODO

Module focus: the backend logic layer for the portal — contribution CRUD,
date/quarter logic, LINQ over lists/DataTables, ORM (later), and secure coding.

Tick boxes **day by day** as you finish. The final item links the module to the
portal project. Hours are from the Training Sheet (WH/UWH totals).

## Day plan (suggested, ~66.5 WH)

| Days | Focus |
| ------ | ------- |
| 1–3 | Intro, VS 2022, Programming Guideline & Commenting |
| 4–6 | Fundamentals: scope, namespaces, enums, DataTable, Date/String/Math, File ops |
| 7–8 | Advanced part 1: types, generics, file system, serialization, base library |
| 9–10 | Advanced part 2: lambda, extension methods, LINQ |
| 11–12 | Advanced part 3: ORM overview, security, dynamic type, DB CRUD with C# |
| 13–14 | TEST — complete demo |

## Topics

### 1. Introduction (2 WH)

- [x] Visual Studio 2022 overview
- [x] Programming Guideline & Commenting

### 2. C# Fundamentals (5 WH + 11.5 UWH)

- [x] History, .NET Framework overview
- [x] Scope & Accessibility — public, private, protected, internal
- [x] Namespace & Libraries
- [x] Enumerations (0.5 WH)
- [x] DataTable & DataView — creating, filtering, sorting and using (2 WH)
- [x] Date / String / Math classes (1 WH)
- [x] File Operations — basic read/write, StreamReader, StreamWriter (1 WH)

### 3. C# Advanced (20 UWH)

- [x] Types — abstract, sealed classes, interfaces (2 WH)
- [x] Generics — classes, methods, collections (6 WH)
- [x] File System & Streams operations in depth — FileStream, BinaryReader/Writer, MemoryStream (3 WH)
- [x] Serialization — JSON, XML (2 WH)
- [x] Important .NET base libraries (3 WH)
- [x] Lambda Expressions (2 WH)
- [x] Extension Methods (2 WH)
- [x] LINQ — queries with DataTable, List (5 WH)
- [x] ORM — overview of ORM tools (8 WH)
- [x] Security — cryptography basics, secure coding (2 WH)
- [x] Dynamic Type — usage and limitations (1 WH)
- [x] Database with C# — CRUD with DB (5 WH)

### 4. TEST — Complete Demo (14 WH + 35 UWH)

- [x] Complete demo as per definition provided

`Demo/` follows the company C# guidelines from the guidelines pack (13/08) -
`#region` structure (Private Members / Public Properties / Constructors /
Public Methods / Private Methods), `///` doc comments on public members,
`enm`-prefixed enum naming. See `NOTES.md` for the .NET Framework/Core notes.

## Link to project

- [x] Contribution model: class + CRUD against MySQL (developer, type, effort,
      date, evidence link)
- [x] Quarter assignment logic: `work_date` gives the quarter (reusable pure function)
- [x] LINQ demo: aggregate contributions per developer
- [x] Basic serialization: JSON of a contribution list
