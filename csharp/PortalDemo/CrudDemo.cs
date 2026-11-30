// CRUD demo using raw MySql.Data ADO.NET.
// MySqlConnection, MySqlCommand, MySqlDataReader — no ORM.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

using MySql.Data.MySqlClient;
using System.Data;

public static class CrudDemo
{
    #region Public Methods

    public static void Run()
    {
        Console.WriteLine("crud demo with plain mysql connection");


        using (var conn = new MySqlConnection(ConnectionString))
        {
            conn.Open();
            ResetSchema(conn);
            Seed(conn);

            EmployeeCrud(conn);
            PeriodCrud(conn);
            ContributionCrud(conn);
            ReviewCrud(conn);
            UserCrud(conn);
        }

        Console.WriteLine("crud demo over");
        Console.WriteLine();
    }

    #endregion

    #region Private Methods — schema + seed

    private static void ResetSchema(MySqlConnection conn)
    {
        var sql = @"
            DROP TABLE IF EXISTS appUser;
            DROP TABLE IF EXISTS review;
            DROP TABLE IF EXISTS contribution;
            DROP TABLE IF EXISTS reviewPeriod;
            DROP TABLE IF EXISTS employee;

            CREATE TABLE employee (
                id INT AUTO_INCREMENT PRIMARY KEY,
                name VARCHAR(100) NOT NULL,
                email VARCHAR(100) NOT NULL UNIQUE,
                role ENUM('JrDeveloper','SrDeveloper','TeamLead','AssistantProjectLead','ProjectLead','ProjectArchitect') NOT NULL,
                managerId INT NULL,
                FOREIGN KEY (managerId) REFERENCES employee(id)
            );

            CREATE TABLE reviewPeriod (
                id INT AUTO_INCREMENT PRIMARY KEY,
                quarterLabel VARCHAR(20) NOT NULL,
                startDate DATE NOT NULL,
                endDate DATE NOT NULL,
                isLocked BOOLEAN NOT NULL DEFAULT FALSE
            );

            CREATE TABLE contribution (
                id INT AUTO_INCREMENT PRIMARY KEY,
                developerId INT NOT NULL,
                workType ENUM('Development','Testing','Documentation','Design','Other') NOT NULL,
                effort DECIMAL(5,2) NOT NULL DEFAULT 0,
                workDate DATE NOT NULL,
                evidenceLink VARCHAR(255) NULL,
                periodId INT NOT NULL,
                createdAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (developerId) REFERENCES employee(id),
                FOREIGN KEY (periodId) REFERENCES reviewPeriod(id)
            );

            CREATE TABLE review (
                id INT AUTO_INCREMENT PRIMARY KEY,
                fromEmployeeId INT NOT NULL,
                toEmployeeId INT NOT NULL,
                direction ENUM('Upward','Downward','Peer') NOT NULL,
                comment TEXT NULL,
                rating TINYINT NOT NULL,
                periodId INT NOT NULL,
                createdAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (fromEmployeeId) REFERENCES employee(id),
                FOREIGN KEY (toEmployeeId) REFERENCES employee(id),
                FOREIGN KEY (periodId) REFERENCES reviewPeriod(id)
            );

            CREATE TABLE appUser (
                id INT AUTO_INCREMENT PRIMARY KEY,
                employeeId INT NOT NULL,
                username VARCHAR(50) NOT NULL UNIQUE,
                passwordHash VARCHAR(255) NOT NULL,
                FOREIGN KEY (employeeId) REFERENCES employee(id)
            );

            ALTER TABLE employee ADD INDEX idxEmployeeManager (managerId);
            ALTER TABLE reviewPeriod ADD INDEX idxReviewPeriodDates (startDate, endDate);
            ALTER TABLE contribution ADD INDEX idxContributionDate (workDate);
        ";

        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.ExecuteNonQuery();
        }
    }

    private static void Seed(MySqlConnection conn)
    {
        using (var tx = conn.BeginTransaction())
        {
            try
            {
                var dhairya = InsertEmployee(conn, tx, "dhairya", "dhairya@mail.com", "ProjectLead", null);
                var hardd = InsertEmployee(conn, tx, "hardd", "hardd@mail.com", "TeamLead", dhairya);
                var ajay = InsertEmployee(conn, tx, "ajay", "ajay@mail.com", "SrDeveloper", hardd);
                var mansi = InsertEmployee(conn, tx, "mansi", "mansi@mail.com", "SrDeveloper", hardd);
                var khushi = InsertEmployee(conn, tx, "khushi", "khushi@mail.com", "JrDeveloper", ajay);
                InsertEmployee(conn, tx, "dhruvil", "dhruvil@mail.com", "JrDeveloper", mansi);

                var q1 = InsertPeriod(conn, tx, "Q1 FY27", new DateTime(2026, 4, 1), new DateTime(2026, 6, 30));

                InsertContribution(conn, tx, ajay, "Development", 4.5m, new DateTime(2026, 5, 12), "https://picsum.photos/seed/contrib42/600/300", q1);
                InsertContribution(conn, tx, khushi, "Testing", 3.0m, new DateTime(2026, 5, 14), "https://picsum.photos/seed/contrib43/600/300", q1);

                InsertReview(conn, tx, khushi, ajay, "Upward", "ajay helped me a lot with joins", 4, q1);

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }

    #endregion

    #region Private Methods — CRUD per entity

    private static void EmployeeCrud(MySqlConnection conn)
    {
        Console.WriteLine("trying employee crud now");

        // Create
        var id = InsertEmployee(conn, null, "sneha", "sneha@mail.com", "JrDeveloper", 3);
        Console.WriteLine($"added sneha with id {id}");

        // Read
        var (name, role) = GetEmployee(conn, id);
        Console.WriteLine($"read her back, she is {name} working as {role}");

        // Update
        UpdateEmployee(conn, id, "SrDeveloper");
        Console.WriteLine($"moved sneha to {GetEmployee(conn, id).role}");

        // Delete
        DeleteEmployee(conn, id);
        Console.WriteLine($"removed sneha, still around {EmployeeExists(conn, id)}");
    }

    private static void PeriodCrud(MySqlConnection conn)
    {
        Console.WriteLine("trying period crud now");

        // Create
        var id = InsertPeriod(conn, null, "Q2 FY27", new DateTime(2026, 7, 1), new DateTime(2026, 9, 30));
        Console.WriteLine($"added Q2 FY27 with id {id}");

        // Read
        var (label, locked) = GetPeriod(conn, id);
        Console.WriteLine($"read period back, it is {label} locked state is {locked}");

        // Update
        UpdatePeriod(conn, id, true);
        Console.WriteLine($"locked Q2 FY27, now it shows {GetPeriod(conn, id).locked}");

        // Delete
        DeletePeriod(conn, id);
        Console.WriteLine($"removed Q2 FY27, still around {PeriodExists(conn, id)}");
    }

    private static void ContributionCrud(MySqlConnection conn)
    {
        Console.WriteLine("trying contribution crud now");

        var q1 = GetPeriodId(conn, "Q1 FY27");
        var ajay = GetEmployeeId(conn, "ajay");

        // Create
        var id = InsertContribution(conn, null, ajay, "Documentation", 2.0m, new DateTime(2026, 5, 20), null, q1);
        Console.WriteLine($"logged documentation for 2 hours with id {id}");

        // Read
        var (workType, effort) = GetContribution(conn, id);
        Console.WriteLine($"found {workType} work for {effort:F2} hours");

        // Update
        UpdateContribution(conn, id, 2.5m);
        Console.WriteLine($"updated effort, now it is {GetContribution(conn, id).effort:F2} hours");

        // Delete
        DeleteContribution(conn, id);
        Console.WriteLine($"removed contribution, still around {ContributionExists(conn, id)}");
    }

    private static void ReviewCrud(MySqlConnection conn)
    {
        Console.WriteLine("trying review crud now");

        var q1 = GetPeriodId(conn, "Q1 FY27");
        var ajay = GetEmployeeId(conn, "ajay");
        var mansi = GetEmployeeId(conn, "mansi");

        // Create
        var id = InsertReview(conn, null, mansi, ajay, "Peer", "solid work this quarter", 4, q1);
        Console.WriteLine($"added peer review with id {id} rated 4 out of 5");

        // Read
        var (direction, rating) = GetReview(conn, id);
        Console.WriteLine($"read review back, it is {direction} rated {rating} out of 5");

        // Update
        UpdateReview(conn, id, 5);
        Console.WriteLine($"changed rating, now it is {GetReview(conn, id).rating} out of 5");

        // Delete
        DeleteReview(conn, id);
        Console.WriteLine($"removed review, still around {ReviewExists(conn, id)}");
    }

    private static void UserCrud(MySqlConnection conn)
    {
        Console.WriteLine("trying user crud now");

        var ajay = GetEmployeeId(conn, "ajay");

        // Create
        var id = InsertUser(conn, null, ajay, "ajay", "hash123");
        Console.WriteLine($"added user ajay with id {id}");

        // Read
        var (username, hash) = GetUser(conn, id);
        Console.WriteLine($"read user back, username is {username}");

        // Update
        UpdateUser(conn, id, "hash456");
        Console.WriteLine($"changed password hash, now it is {GetUser(conn, id).hash}");

        // Delete
        DeleteUser(conn, id);
        Console.WriteLine($"removed user, still around {UserExists(conn, id)}");
    }

    #endregion

    #region Private Methods — employee sql

    private static int InsertEmployee(MySqlConnection conn, MySqlTransaction? tx, string name, string email, string role, int? managerId)
    {
        string sql = "INSERT INTO employee (name, email, role, managerId) VALUES (@name, @email, @role, @managerId)";
        using (var cmd = new MySqlCommand(sql, conn, tx))
        {
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@managerId", managerId ?? (object)DBNull.Value);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }
    }

    private static (string name, string role) GetEmployee(MySqlConnection conn, int id)
    {
        string sql = "SELECT name, role FROM employee WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return (reader.GetString(0), reader.GetString(1));
                }
            }
        }
        throw new Exception("employee not found");
    }

    private static void UpdateEmployee(MySqlConnection conn, int id, string role)
    {
        string sql = "UPDATE employee SET role = @role WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static void DeleteEmployee(MySqlConnection conn, int id)
    {
        string sql = "DELETE FROM employee WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static bool EmployeeExists(MySqlConnection conn, int id)
    {
        string sql = "SELECT COUNT(id) FROM employee WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    private static int GetEmployeeId(MySqlConnection conn, string name)
    {
        string sql = "SELECT id FROM employee WHERE name = @name";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@name", name);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    #endregion

    #region Private Methods — period sql

    private static int InsertPeriod(MySqlConnection conn, MySqlTransaction? tx, string label, DateTime start, DateTime end)
    {
        string sql = "INSERT INTO reviewPeriod (quarterLabel, startDate, endDate, isLocked) VALUES (@label, @start, @end, 0)";
        using (var cmd = new MySqlCommand(sql, conn, tx))
        {
            cmd.Parameters.AddWithValue("@label", label);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }
    }

    private static (string label, bool locked) GetPeriod(MySqlConnection conn, int id)
    {
        string sql = "SELECT quarterLabel, isLocked FROM reviewPeriod WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return (reader.GetString(0), reader.GetBoolean(1));
                }
            }
        }
        throw new Exception("period not found");
    }

    private static void UpdatePeriod(MySqlConnection conn, int id, bool locked)
    {
        string sql = "UPDATE reviewPeriod SET isLocked = @locked WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@locked", locked);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static void DeletePeriod(MySqlConnection conn, int id)
    {
        string sql = "DELETE FROM reviewPeriod WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static bool PeriodExists(MySqlConnection conn, int id)
    {
        string sql = "SELECT COUNT(id) FROM reviewPeriod WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    private static int GetPeriodId(MySqlConnection conn, string label)
    {
        string sql = "SELECT id FROM reviewPeriod WHERE quarterLabel = @label";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@label", label);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    #endregion

    #region Private Methods — contribution sql

    private static int InsertContribution(MySqlConnection conn, MySqlTransaction? tx, int developerId, string workType, decimal effort, DateTime workDate, string? evidenceLink, int periodId)
    {
        string sql = "INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId) VALUES (@dev, @type, @effort, @date, @link, @period)";
        using (var cmd = new MySqlCommand(sql, conn, tx))
        {
            cmd.Parameters.AddWithValue("@dev", developerId);
            cmd.Parameters.AddWithValue("@type", workType);
            cmd.Parameters.AddWithValue("@effort", effort);
            cmd.Parameters.AddWithValue("@date", workDate);
            cmd.Parameters.AddWithValue("@link", evidenceLink ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@period", periodId);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }
    }

    private static (string workType, decimal effort) GetContribution(MySqlConnection conn, int id)
    {
        string sql = "SELECT workType, effort FROM contribution WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return (reader.GetString(0), reader.GetDecimal(1));
                }
            }
        }
        throw new Exception("contribution not found");
    }

    private static void UpdateContribution(MySqlConnection conn, int id, decimal effort)
    {
        string sql = "UPDATE contribution SET effort = @effort WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@effort", effort);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static void DeleteContribution(MySqlConnection conn, int id)
    {
        string sql = "DELETE FROM contribution WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static bool ContributionExists(MySqlConnection conn, int id)
    {
        string sql = "SELECT COUNT(id) FROM contribution WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    #endregion

    #region Private Methods — review sql

    private static int InsertReview(MySqlConnection conn, MySqlTransaction? tx, int fromId, int toId, string direction, string? comment, int rating, int periodId)
    {
        string sql = "INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId) VALUES (@from, @to, @dir, @comment, @rating, @period)";
        using (var cmd = new MySqlCommand(sql, conn, tx))
        {
            cmd.Parameters.AddWithValue("@from", fromId);
            cmd.Parameters.AddWithValue("@to", toId);
            cmd.Parameters.AddWithValue("@dir", direction);
            cmd.Parameters.AddWithValue("@comment", comment ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@rating", rating);
            cmd.Parameters.AddWithValue("@period", periodId);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }
    }

    private static (string direction, int rating) GetReview(MySqlConnection conn, int id)
    {
        string sql = "SELECT direction, rating FROM review WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return (reader.GetString(0), reader.GetInt32(1));
                }
            }
        }
        throw new Exception("review not found");
    }

    private static void UpdateReview(MySqlConnection conn, int id, int rating)
    {
        string sql = "UPDATE review SET rating = @rating WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@rating", rating);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static void DeleteReview(MySqlConnection conn, int id)
    {
        string sql = "DELETE FROM review WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static bool ReviewExists(MySqlConnection conn, int id)
    {
        string sql = "SELECT COUNT(id) FROM review WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    #endregion

    #region Private Methods — user sql

    private static int InsertUser(MySqlConnection conn, MySqlTransaction? tx, int employeeId, string username, string passwordHash)
    {
        string sql = "INSERT INTO appUser (employeeId, username, passwordHash) VALUES (@emp, @user, @hash)";
        using (var cmd = new MySqlCommand(sql, conn, tx))
        {
            cmd.Parameters.AddWithValue("@emp", employeeId);
            cmd.Parameters.AddWithValue("@user", username);
            cmd.Parameters.AddWithValue("@hash", passwordHash);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }
    }

    private static (string username, string hash) GetUser(MySqlConnection conn, int id)
    {
        string sql = "SELECT username, passwordHash FROM appUser WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return (reader.GetString(0), reader.GetString(1));
                }
            }
        }
        throw new Exception("user not found");
    }

    private static void UpdateUser(MySqlConnection conn, int id, string hash)
    {
        string sql = "UPDATE appUser SET passwordHash = @hash WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@hash", hash);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static void DeleteUser(MySqlConnection conn, int id)
    {
        string sql = "DELETE FROM appUser WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private static bool UserExists(MySqlConnection conn, int id)
    {
        string sql = "SELECT COUNT(id) FROM appUser WHERE id = @id";
        using (var cmd = new MySqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    #endregion

    #region Private Members

    private static string ConnectionString =>
        Environment.GetEnvironmentVariable("PORTAL_DB_CONNECTION")
        ?? "Server=localhost;Database=appraisal_portal;Uid=root;Pwd=12345678;";

    #endregion
}
