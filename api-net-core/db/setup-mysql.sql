-- Local MySQL bootstrap for the Appraisal Portal .NET Core demo.
-- Run once as a MySQL administrator:
--   mysql -h 127.0.0.1 -P 3306 -u root -p < api-net-core/db/setup-mysql.sql
--
-- BasicApi creates the tables at startup. Sample rows are added separately by
-- POST /api/v1/demo/seed in Development. This script creates the local database
-- and demo user used by ConnectionStrings:Portal.

CREATE DATABASE IF NOT EXISTS appraisal_portal_demo
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

CREATE USER IF NOT EXISTS 'appraisal'@'localhost'
  IDENTIFIED BY 'Appraisal#2026';

ALTER USER 'appraisal'@'localhost'
  IDENTIFIED BY 'Appraisal#2026';

GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, INDEX
  ON appraisal_portal_demo.* TO 'appraisal'@'localhost';
FLUSH PRIVILEGES;

-- Sanity check:
--   mysql -h 127.0.0.1 -P 3306 -u appraisal -p appraisal_portal_demo -e "SHOW TABLES;"
