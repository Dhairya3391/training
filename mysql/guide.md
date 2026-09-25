# MySQL Guide — appraisal_portal, topic by topic

Database: `appraisal_portal` (see `project/schema.sql`).
Setup once: run `project/schema.sql`, then
`project/demo/04_DML/01_insert_sample_data.sql`
(8 employees, 4 quarters, Q1 FY27 = periodId 4 is the open quarter).
After that every folder below runs on its own. In Workbench: open the
file, run ONE query (lightning bolt), check the grid matches the comment
above it.

Rules everywhere (same as `project/demo/FLOW.md`): keywords UPPERCASE,
identifiers camelCase, no `SELECT *`, `COUNT(id)` not `COUNT(*)`,
`BETWEEN` dates in brackets, one-row lookups get `LIMIT 1`,
procedure params `p_`, locals `v_` (`@var` only for PREPARE).

## 01_Introduction — `01_Introduction/overview.sql`

Workbench = Navigator (schemas/tables) + query tab + result grid +
Server Status / Data Export. Say: "I write one query, run it, and check
the grid before moving on — every demo in this module is used that way."

## 02_DDL — `02_DDL/create_alter_drop.sql`

CREATE / ALTER / DROP = table shape. Say: "this is how employee and
contribution were first created; ALTER added columns like evidenceLink
later; the demo uses a scratch table so portal tables are never at risk."

## 03_DML — `03_DML/insert_update_delete.sql`

INSERT / UPDATE / DELETE = rows. Say: "the contribution form is one
INSERT per thing done; UPDATE fixes effort; DELETE removes a wrong entry.
The demo cleans its own row first so it reruns cleanly."

## 04_DQL — `04_DQL/select_where_orderby_groupby_having.sql`

SELECT + WHERE (filter rows) + ORDER BY (sort grid) + GROUP BY (collapse
per developer) + HAVING (filter groups — WHERE can't see SUM since it
runs before grouping). Say: "the grid filter is WHERE, the totals behind
the report are GROUP BY, the 'only totals above X' is HAVING."

## 05_Joins — `05_Joins/inner_left_right.sql`

INNER = matches both sides (contribution + name). Self-join on
managerId = org chart / treeview. LEFT = everyone, NULLs where nothing
logged (finds who did nothing). RIGHT = same, tables flipped. Say:
"grids show names not ids via joins; the manager scope is a self-join;
the gap report is a LEFT JOIN with IS NULL."

## 06_Aggregates — `06_Aggregates/sum_count_avg_min_max_ifnull.sql`

SUM (total effort), COUNT(id) (entries), AVG (ratings), MIN/MAX (range),
IFNULL (fallback text for evidenceLink/comment so grids never show null).
Say: "the report is SUM + AVG grouped per developer; IFNULL is only display."

## 07_Subqueries — `07_Subqueries/nested_and_correlated.sql`

Nested = inner query runs once (above-average filter, IN list of 5-star
reviewees). Correlated = EXISTS/NOT EXISTS checks per outer row (has
logged / gap list). Say: "nested computes the threshold once; EXISTS
stops at the first match per person."

## 08_Unions — `08_Unions/union_vs_union_all.sql`

UNION stacks and dedupes (slower); UNION ALL stacks and keeps duplicates
(faster). Same columns both sides. Say: "one dropdown list from two
roles; the count proof in the file shows dedupe vs double."

## 09_Other — `09_Other/`

* `01_index.sql` — fast lookup path. FKs auto-indexed; extras are
  idxEmployeeManager, idxReviewPeriodDates, idxContributionDate. Say:
  "the quarterly report filters workDate, so that column is indexed."
* `02_function.sql` — QuarterOf(date) returns Q1..Q4. Say: "one reusable
  calculation instead of repeating quarter math in every report."
* `03_trigger.sql` — BEFORE INSERT on contribution rejects locked
  quarters with SIGNAL 45000. Say: "enforced at the database so no app
  path can write into a finalised period; test with a locked periodId."
* `04_cte.sql` — WITH names a temp result; WITH RECURSIVE walks the org
  (anchor + UNION ALL step). Say: "plain CTE simplifies the quarter
  totals; recursive CTE returns the whole team under a manager."

## 10_Stored_Procedures — `10_Stored_Procedures/`

* `01_cursor.sql` — DECLARE/OPEN/FETCH/CLOSE loop. Say: "totals use SUM;
  cursors are only for row-by-row logic."
* `02_temptable.sql` — temp tables live per connection; report sums
  effort + ratings separately then joins. Say: "this avoids the row
  multiplication that double-counts SUM when both raw tables join at once."
* `03_prepare.sql` — PREPARE/EXECUTE string SQL with `?` + USING @var.
  Say: "the period is only known at runtime, so the query is built then;
  PREPARE needs a session @variable, not a local."

## 11_Views — `11_Views/quarter_effort_view.sql`

Saved query behaving like a table: vQuarterEffort (totals per developer
per quarter), vAppraisalSummary (with names). Say: "the app runs one
simple SELECT; the GROUP BY lives in the view, and grants can expose the
view without the base table."

## 12_Backup_Restore — `12_Backup_Restore/backup_restore.sql`

`mysqldump ... > file` out (terminal), `mysql ... < file` back in.
Say: "snapshot before locking a quarter, restore after a bad import;
the _backup table in the file is just a learning shortcut with a
row-count proof."

## 13_Explain — `13_Explain/explain_plan.sql`

Query plan: type ALL + key NULL = full scan (bad); range/ref + key
idxContributionDate = index used (good). Say: "I run EXPLAIN on the date
filter and confirm the key appears and rows drops."

## 14_Transactions — `14_Transactions/commit_rollback.sql`

START TRANSACTION … COMMIT = all-or-nothing save; ROLLBACK = undo since
start. Say: "contribution + review commit together so the report never
sees half-written data; the failure path is commented so it never runs
by accident."

## 15_TEST — `15_TEST/complete_demo.sql` + `WHAT_TO_SHOW.md`

End-to-end on Q1 FY27: (1) report, (2) view matches report, (3) org
chain, (4) locked insert rejected, (5) EXPLAIN uses index, (6) auth
check. Say: "same data, every topic exercised once." For the meeting,
follow `15_TEST/WHAT_TO_SHOW.md` (5-minute + 15-minute paths, likely
questions).

## Role permissions (reconciler feedback) — `scripts/role_permission.sql`

appRole (6 titles) + permission (codes like period.lock) +
appRolePermission (grant = INSERT, revoke = DELETE). Say: "capabilities
are data not hardcoded logic; the API checks one EXISTS join; TeamLead
matches SrDeveloper on purpose — wider scope comes from the org tree."
