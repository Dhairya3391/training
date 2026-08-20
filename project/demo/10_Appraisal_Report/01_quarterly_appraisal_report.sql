-- ===========================================================
-- 10_Appraisal_Report : 01_quarterly_appraisal_report.sql
-- the report the schema exists for : one row per developer per
-- quarter, effort logged + all 3 review directions rolled
-- together.
--
-- watch out : joining employee -> contribution -> review
-- directly multiplies rows. a dev with 3 contributions and 3
-- reviews in a quarter would get 3 x 3 = 9 rows, so SUM(effort)
-- would count each contribution 3 times. fix : SUM each table on
-- its own first (subquery below), so each side is already one
-- row per dev per quarter, THEN join those two results together.
-- ===========================================================

USE appraisal_portal;

-- 1) summary : effort logged + overall rating, all directions blended
SELECT
    e.name                                  AS developerName,
    rp.quarterLabel,
    COALESCE(contrib.totalEffort, 0)        AS totalEffortLogged,
    COALESCE(contrib.contributionCount, 0)  AS contributionCount,
    COALESCE(rec.avgRatingReceived, 0)      AS avgRatingReceived,
    COALESCE(rec.reviewsReceived, 0)        AS reviewsReceived
FROM employee e
CROSS JOIN reviewPeriod rp
LEFT JOIN (
    SELECT developerId, periodId,
           SUM(effort)  AS totalEffort,
           COUNT(id)    AS contributionCount
    FROM contribution
    GROUP BY developerId, periodId
) contrib ON contrib.developerId = e.id AND contrib.periodId = rp.id
LEFT JOIN (
    SELECT toEmployeeId, periodId,
           ROUND(AVG(rating), 2) AS avgRatingReceived,
           COUNT(id)             AS reviewsReceived
    FROM review
    GROUP BY toEmployeeId, periodId
) rec ON rec.toEmployeeId = e.id AND rec.periodId = rp.id
ORDER BY rp.quarterLabel, e.name;

-- 2) same idea but split by review direction (upward / downward / peer)
--    instead of blended - scope.md says the app should weight these
--    differently later, this just gets the three numbers out separately
SELECT
    e.name           AS developerName,
    rp.quarterLabel,
    ROUND(AVG(CASE WHEN r.direction = 'Upward'   THEN r.rating END), 2) AS avgUpwardRating,
    ROUND(AVG(CASE WHEN r.direction = 'Downward' THEN r.rating END), 2) AS avgDownwardRating,
    ROUND(AVG(CASE WHEN r.direction = 'Peer'     THEN r.rating END), 2) AS avgPeerRating,
    COUNT(r.id)      AS totalReviewsReceived
FROM employee e
CROSS JOIN reviewPeriod rp
LEFT JOIN review r ON r.toEmployeeId = e.id AND r.periodId = rp.id
GROUP BY e.id, e.name, rp.id, rp.quarterLabel
HAVING totalReviewsReceived > 0
ORDER BY rp.quarterLabel, e.name;
