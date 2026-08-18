-- ===========================================================
-- 06_Aggr_Function : 04_ifnull.sql
-- IFNULL() : fallback text for the nullable columns
-- (evidenceLink, review.comment) so grids don't render "null".
-- ===========================================================

USE appraisal_portal;

SELECT id, developerId, workType,
       IFNULL(evidenceLink, 'no evidence attached') AS evidenceLink
FROM contribution;

SELECT id, fromEmployeeId, toEmployeeId,
       IFNULL(comment, '(no comment left)') AS comment
FROM review;
