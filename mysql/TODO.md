# MySQL — Training TODO

Module focus: the database behind the appraisal portal — self-referential
hierarchy, quarter tagging, and the JOIN-heavy appraisal report.

Tick boxes **day by day** as you finish. The final item links the module to the
portal project. Hours are from the Training Sheet (WH totals).

## Day plan (suggested, ~32 WH)

| Days | Focus |
| ------ | ------- |
| 1–2 | Intro + Workbench, DDL, DML, DQL |
| 3 | JOINs, aggregates, subqueries, UNION |
| 4 | Index/Function/Trigger/CTE, stored procedures, Views |
| 5 | Backup/Restore, EXPLAIN, Transactions |
| 6–7 | TEST — complete demo + project link |

## Topics

### 1. Introduction (8 WH)

- [x] Overview of Workbench
- [x] Programming Guideline

### 2. DDL

- [x] CREATE, ALTER, DROP tables

### 3. DML

- [x] INSERT, UPDATE, DELETE rows

### 4. DQL

- [x] SELECT, WHERE, ORDER BY
- [x] GROUP BY, HAVING

### 5. JOINs

- [x] INNER JOIN with examples
- [x] LEFT JOIN with examples
- [x] RIGHT JOIN with examples

### 6. Aggregate Functions

- [x] SUM, COUNT, AVG, MIN, MAX
- [x] IFNULL

### 7. Subqueries (5 WH)

- [x] Nested queries
- [x] Correlated subqueries

### 8. Unions

- [x] UNION vs UNION ALL differences

### 9. Index, Function, Trigger, CTE (4 WH)

- [x] Index
- [x] Function
- [x] Trigger
- [x] CTE

### 10. Stored Procedure (6 WH)

- [x] Cursor
- [x] TempTable
- [x] Prepare Statement

### 11. Views (15 UWH)

- [x] Creating and using views

### 12. Backup / Restore (2 WH)

- [x] Backup and restore methods

### 13. EXPLAIN Keyword

- [x] Using EXPLAIN for query optimization

### 14. Transactions (1 WH)

- [x] COMMIT, ROLLBACK

### 15. TEST — Complete Demo (6 WH + 9 UWH)

- [x] Working demo covering the topics above

## Link to project

- [x] Write `schema.sql` for the portal: `employee` (self-referential, 6 roles),
      `contribution`, `review`, `review_period`, `user`
- [x] Query: quarterly appraisal report — JOIN contributions + all review
      directions, GROUP BY employee per quarter
- [x] Index date columns used for quarter filtering
- [x] Show CTE/recursive query for the org chain
- [x] Role permissions tables (reconciler feedback): `appRole`,
      `permission`, `appRolePermission` + seed + auth-check queries

See `project/demo/` — full runnable walkthrough of the above (01_Database
through 11_Stored_Procedure), verified against the mysql-appraisal
container. `project/demo/FLOW.md` has the folder-by-folder breakdown.
