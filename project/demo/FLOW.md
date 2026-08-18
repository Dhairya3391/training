# Appraisal Portal — SQL Demo (13/08)

Walkthrough of the `appraisal_portal` schema (`../schema.sql`, `../scope.md`),
split into numbered folders same as the mysql module folders were laid out.
Open a file in Workbench (File → Open SQL Script) and run it, or run whole
folders in order top to bottom.

## Flow

| Folder | What it shows | Maps to |
| --- | --- | --- |
| `01_Database` | drops + recreates `appraisal_portal` so the whole thing can be replayed from scratch | — |
| `02_Tables` | `employee`, `appUser`, `reviewPeriod`, `contribution`, `review` + indexes | `../schema.sql` |
| `03_DDL` | ALTER / RENAME TABLE / TRUNCATE / DROP | mysql/TODO.md §2 |
| `04_DML` | seed data (4 quarters, 8 people, not everyone joined at the same time) + UPDATE/DELETE | mysql/TODO.md §3 |
| `05_DQL` | SELECT, WHERE, ORDER BY, LIMIT/OFFSET | mysql/TODO.md §4 |
| `06_Aggr_Function` | MIN, MAX, SUM, IFNULL | mysql/TODO.md §6 |
| `07_Data_Aggr` | GROUP BY, HAVING | mysql/TODO.md §4 |
| `08_JOINS` | INNER / LEFT / RIGHT, incl. the manager self-join | mysql/TODO.md §5 |
| `09_Subquery_CTE` | recursive CTE for the org chain + a correlated subquery | mysql/TODO.md §9 |
| `10_Appraisal_Report` | the actual report - effort + all review directions per developer per quarter | scope.md backend challenge |
| `11_Stored_Procedure` | cursor, temp table, prepare/execute, and the report wrapped as a callable procedure | mysql/TODO.md §10 |

## Running it

1. `01_Database/01_create_database.sql` first — resets `appraisal_portal`
   completely so nothing from a previous run is left over.
2. Then each folder in order. Every file starts with `USE appraisal_portal;`
   so they can be run one at a time too, once the tables exist.
3. `03_DDL` and `04_DML` change data on purpose — re-run from step 1 to get
   back to a clean state.

## Query rules (13/08)

Went back over every file here after getting the guidelines pack and fixed
it up to match the mysql query rules doc:
- keywords uppercase (`SELECT`, `FROM`, `WHERE`, ...), identifiers stay
  camelCase per `../schema.sql`'s own rule
- no `SELECT *` anywhere, columns always listed out
- `COUNT(id)` not `COUNT(*)`
- `BETWEEN` date ranges wrapped in brackets
- lookups expected to return one row get `LIMIT 1`
- stored procedure parameters get a `p_` prefix, local variables a `v_`
  prefix (`11_Stored_Procedure/03_prepare_statement.sql` has the one
  necessary exception - `PREPARE` only accepts an `@` session variable,
  tested it, a local one throws a syntax error)

## The report double-counting thing (10_Appraisal_Report)

First pass at the appraisal report just joined `employee` to `contribution`
to `review` directly and the totals were way off. Took me a bit to figure
out why: if a dev has 3 contributions and 2 reviews in a quarter, that join
produces 6 rows, so `SUM(effort)` counts every contribution twice. Fixed by
summing `contribution` and `review` separately first (one row per developer
per quarter each), then joining those already-summed results together
instead. Same fix shows up again with temp tables in `11_Stored_Procedure`.
