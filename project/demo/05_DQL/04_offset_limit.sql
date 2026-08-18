-- ===========================================================
-- 05_DQL : 04_offset_limit.sql
-- LIMIT / OFFSET : the pagination pattern the contributions
-- datagrid uses (server-side paging, page size 5).
-- ===========================================================

USE appraisal_portal;

-- page 1 : first 5 contributions, most recent first
SELECT id, developerId, workType, workDate
FROM contribution
ORDER BY workDate DESC
LIMIT 5;

-- page 2 : next 5 rows
SELECT id, developerId, workType, workDate
FROM contribution
ORDER BY workDate DESC
LIMIT 5 OFFSET 5;

-- equivalent explicit offset,count form
SELECT id, developerId, workType, workDate
FROM contribution
ORDER BY workDate DESC
LIMIT 5, 5;
