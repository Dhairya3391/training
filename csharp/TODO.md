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

- [ ] Visual Studio 2022 overview
- [x] Programming Guideline & Commenting

### 2. C# Fundamentals (5 WH + 11.5 UWH)

- [x] History, .NET Framework overview
- [x] Scope & Accessibility — public, private, protected, internal
- [x] Namespace & Libraries
- [x] Enumerations (0.5 WH)
- [ ] DataTable — creating and using (2 WH)
- [ ] Date / String / Math classes (1 WH)
- [ ] File Operations — basic read/write (1 WH)

### 3. C# Advanced (20 UWH)

- [x] Types — abstract, sealed classes, interfaces (2 WH)
- [ ] Generics — classes, methods, collections (6 WH)
- [ ] File System operations in depth (3 WH)
- [ ] Serialization — JSON, XML (2 WH)
- [ ] Important .NET base libraries (3 WH)
- [ ] Lambda Expressions (2 WH)
- [ ] Extension Methods (2 WH)
- [ ] LINQ — queries with DataTable, List (5 WH)
- [ ] ORM — overview of ORM tools (8 WH)
- [ ] Security — cryptography basics, secure coding (2 WH)
- [ ] Dynamic Type — usage and limitations (1 WH)
- [ ] Database with C# — CRUD with DB (5 WH)

### 4. TEST — Complete Demo (14 WH + 35 UWH)

- [ ] Complete demo as per definition provided

`Demo/` follows the company C# guidelines from the guidelines pack (13/08) -
`#region` structure (Private Members / Public Properties / Constructors /
Public Methods / Private Methods), `///` doc comments on public members,
`enm`-prefixed enum naming. See `NOTES.md` for the .NET Framework/Core notes.

## Link to project

- [ ] Contribution model: class + CRUD against MySQL (developer, type, effort,
      date, evidence link)
- [ ] Quarter assignment logic: `work_date` → quarter (reusable pure function)
- [ ] LINQ demo: aggregate contributions per developer
- [ ] Basic serialization: JSON of a contribution list
