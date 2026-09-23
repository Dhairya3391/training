# WHAT TO SHOW (reconciliation / viva walkthrough)

Database: `appraisal_portal`. Setup once: run `project/schema.sql`,
then `project/demo/04_DML/01_insert_sample_data.sql`
(8 people, 4 quarters, Q1 FY27 open). Each step = open the file,
run ONE query, read the grid.

## 5-minute path (if time is short)

1. **Report** — open `15_TEST/complete_demo.sql`, run block 1.
   Say: "effort and ratings are summed separately first, then joined,
   otherwise rows multiply and SUM double-counts."
2. **Org chain** — run block 3.
   Say: "recursive CTE walks managerId; this scopes the team grid
   and the DevExtreme treeview."
3. **Lock guard** — uncomment + run block 4, show the error.
   Say: "trigger rejects writes into a locked quarter even if the
   app forgets to check isLocked."
4. **Index proof** — run block 5.
   Say: "EXPLAIN shows range + idxContributionDate, not a full scan."
5. **Permissions** — run block 6.
   Say: "grant is INSERT, revoke is DELETE, no code change."

## 15-minute path (full module)

| Order | Folder | File | Show |
| --- | --- | --- | --- |
| 1 | 02_DDL | create_alter_drop.sql | scratch table create/alter/drop |
| 2 | 03_DML | insert_update_delete.sql | log, fix, remove one entry |
| 3 | 04_DQL | select_where_orderby_groupby_having.sql | filter, sort, GROUP BY, HAVING |
| 4 | 05_Joins | inner_left_right.sql | names not ids, self-join, who logged nothing |
| 5 | 06_Aggregates | sum_count_avg_min_max_ifnull.sql | report totals + NULL fallbacks |
| 6 | 07_Subqueries | nested_and_correlated.sql | above-average, EXISTS gap |
| 7 | 08_Unions | union_vs_union_all.sql | stacked list + count proof |
| 8 | 09_Other | 01_index / 02_function / 03_trigger / 04_cte | index, QuarterOf, lock trigger, org chain |
| 9 | 10_Stored_Procedures | 01_cursor / 02_temptable / 03_prepare | loop, temp report, dynamic filter |
| 10 | 11_Views | quarter_effort_view.sql | same totals, one simple SELECT |
| 11 | 12_Backup_Restore | backup_restore.sql | mysqldump commands + backup table counts |
| 12 | 13_Explain | explain_plan.sql | range + key vs ALL |
| 13 | 14_Transactions | commit_rollback.sql | contribution + review commit together |
| 14 | 15_TEST | complete_demo.sql | blocks 1-6, all green |

## Likely questions + one-line answers

* "Why temp tables in the report?" — joining both raw tables at once
  multiplies rows; pre-aggregating keeps one row per developer.
* "UNION vs UNION ALL?" — UNION dedupes and is slower; UNION ALL keeps
  everything and is faster.
* "WHERE vs HAVING?" — WHERE filters rows before grouping, HAVING
  filters groups after SUM/COUNT.
* "How is a locked quarter enforced twice?" — app checks isLocked;
  trigger rejects the INSERT anyway (defence in depth).
* "Cursor vs SUM?" — SUM for totals; cursor only for row-by-row logic.
* "Backup vs safety copy?" — mysqldump is the real backup; the
  `_backup` table is just a learning shortcut.
