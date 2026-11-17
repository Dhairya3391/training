-- 06_indexes.sql (02_Tables)
-- added after every table exists, on columns the report and
-- treeview queries actually filter / join on. FK columns get
-- their own index automatically, so only extra lookups go here.
-- Author: dhairya

USE appraisal_portal;

ALTER TABLE employee
    ADD INDEX idxEmployeeManager (managerId);

ALTER TABLE reviewPeriod
    ADD INDEX idxReviewPeriodDates (startDate, endDate);

ALTER TABLE contribution
    ADD INDEX idxContributionDate (workDate);
