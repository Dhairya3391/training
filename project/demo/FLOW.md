# Appraisal Portal — SQL Demo

Step-by-step walkthrough of the `appraisal_portal` database for the
Developer Contribution & 360° Appraisal Portal (see `../scope.md` and
`../schema.sql`). Each numbered folder is one step, and later folders use
the tables and data created by earlier ones — go in order.

## How to run this

1. Open MySQL Workbench and connect to your local server.
2. Run `01_Database/01_create_database.sql` first. It drops and recreates
   `appraisal_portal`, so you always start from a clean, empty database.
3. Run each folder after that in order, `02_Tables` through
   `11_Stored_Procedure`. Every file starts with `USE appraisal_portal;`,
   so once the tables exist you can also open and run a single file on its
   own without redoing everything before it.
4. `03_DDL` and `04_DML` change data on purpose (ALTER/RENAME/TRUNCATE/DROP,
   then sample INSERT/UPDATE/DELETE). If you want a clean copy again, just
   re-run from step 2.

## The flow, one folder at a time

| Folder | What it covers |
| --- | --- |
| `01_Database` | Create the database |
| `02_Tables` | Create the 5 tables (`employee`, `appUser`, `reviewPeriod`, `contribution`, `review`) and their indexes |
| `03_DDL` | `ALTER TABLE`, `RENAME TABLE`, `TRUNCATE TABLE`, `DROP TABLE` |
| `04_DML` | `INSERT` sample data (8 employees, 4 quarters, contributions, reviews), then `UPDATE` / `DELETE` |
| `05_DQL` | `SELECT`, `WHERE`, `ORDER BY`, `LIMIT` / `OFFSET` |
| `06_Aggr_Function` | `MIN`, `MAX`, `SUM`, `IFNULL` |
| `07_Data_Aggr` | `GROUP BY`, `HAVING` |
| `08_JOINS` | `INNER JOIN`, `LEFT JOIN`, `RIGHT JOIN`, plus the manager self-join |
| `09_Subquery_CTE` | subquery, correlated subquery, recursive CTE for the org chart |
| `10_Appraisal_Report` | the actual report: effort + reviews rolled up per developer per quarter |
| `11_Stored_Procedure` | cursor, temp table, prepared statement, and the report wrapped as a callable procedure |

Every `.sql` file covers one topic only and is commented above each query.
Read the comment, run that one query, then check the result matches what
the comment says it should show before moving to the next one.

## Query rules used throughout

- Keywords uppercase (`SELECT`, `FROM`, `WHERE`, ...); identifiers stay
  camelCase, matching `../schema.sql`.
- No `SELECT *` — always list the columns you need.
- `COUNT(id)`, not `COUNT(*)`.
- Date ranges with `BETWEEN` are wrapped in brackets.
- A lookup expected to return one row gets `LIMIT 1`.
- Stored procedure parameters use a `p_` prefix, local variables a `v_`
  prefix. One exception: `PREPARE` only accepts a session `@variable`, not
  a local one — see `11_Stored_Procedure/03_prepare_statement.sql`.

## Why the appraisal report sums things separately first

`10_Appraisal_Report` and `11_Stored_Procedure/02_temp_table.sql` both hit
the same trap: joining `employee` straight to both `contribution` and
`review` at once multiplies rows. A developer with 3 contributions and 2
reviews in a quarter would produce 3 × 2 = 6 rows from that join, so
`SUM(effort)` would count each contribution twice.

The fix: `SUM()` (or `COUNT()`/`AVG()`) each table on its own first, so
each side is already one row per developer per quarter, and only then join
those two already-summed results together.
