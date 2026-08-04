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

- [ ] Overview of Workbench
- [ ] Programming Guideline

### 2. DDL

- [ ] CREATE, ALTER, DROP tables

### 3. DML

- [ ] INSERT, UPDATE, DELETE rows

### 4. DQL

- [ ] SELECT, WHERE, ORDER BY
- [ ] GROUP BY, HAVING

### 5. JOINs

- [ ] INNER JOIN with examples
- [ ] LEFT JOIN with examples
- [ ] RIGHT JOIN with examples

### 6. Aggregate Functions

- [ ] SUM, COUNT, AVG, MIN, MAX
- [ ] IFNULL

### 7. Subqueries (5 WH)

- [ ] Nested queries
- [ ] Correlated subqueries

### 8. Unions

- [ ] UNION vs UNION ALL differences

### 9. Index, Function, Trigger, CTE (4 WH)

- [ ] Index
- [ ] Function
- [ ] Trigger
- [ ] CTE

### 10. Stored Procedure (6 WH)

- [ ] Cursor
- [ ] TempTable
- [ ] Prepare Statement

### 11. Views (15 UWH)

- [ ] Creating and using views

### 12. Backup / Restore (2 WH)

- [ ] Backup and restore methods

### 13. EXPLAIN Keyword

- [ ] Using EXPLAIN for query optimization

### 14. Transactions (1 WH)

- [ ] COMMIT, ROLLBACK

### 15. TEST — Complete Demo (6 WH + 9 UWH)

- [ ] Working demo covering the topics above

## Link to project

- [ ] Write `schema.sql` for the portal: `employee` (self-referential, 6 roles),
      `contribution`, `review`, `review_period`, `user`
- [ ] Query: quarterly appraisal report — JOIN contributions + all review
      directions, GROUP BY employee per quarter
- [ ] Index date columns used for quarter filtering
- [ ] Show CTE/recursive query for the org chain
