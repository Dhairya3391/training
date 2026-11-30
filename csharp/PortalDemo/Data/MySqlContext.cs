// simple wrapper around raw mysql, so callers dont deal with connections directly.
// one connection is shared, and RunInTransaction makes a bunch of writes atomic.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

using MySql.Data.MySqlClient;

public class MySqlContext : IDisposable
{
    string _cs;
    MySqlConnection? _conn;
    MySqlTransaction? _tx;
    bool _done;

    public MySqlContext(string connectionString)
    {
        _cs = connectionString;
    }

    // open once, reuse everywhere. needed so transactions actually cover everything.
    public MySqlConnection Conn
    {
        get
        {
            if (_conn == null)
            {
                _conn = new MySqlConnection(_cs);
                _conn.Open();
            }
            return _conn;
        }
    }

    MySqlCommand cmd(string sql)
    {
        var c = new MySqlCommand(sql, Conn);
        if (_tx != null) c.Transaction = _tx;
        return c;
    }

    public void ResetSchema()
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
            );";
        using var c = cmd(sql);
        c.ExecuteNonQuery();
    }

    // run these together, commit if all good else rollback
    public void RunInTransaction(Action<MySqlContext> work)
    {
        using var t = Conn.BeginTransaction();
        _tx = t;
        try
        {
            work(this);
            t.Commit();
        }
        catch
        {
            t.Rollback();
            throw;
        }
        finally
        {
            _tx = null;
        }
    }

    public void Dispose()
    {
        if (_done) return;
        _done = true;
        if (_conn != null)
        {
            _conn.Dispose();
            _conn = null;
        }
    }

    // employees
    public int InsertEmployee(PortalEmployee e)
    {
        using var c = cmd("INSERT INTO employee (name, email, role, managerId) VALUES (@n, @e, @r, @m)");
        c.Parameters.AddWithValue("@n", e.Name);
        c.Parameters.AddWithValue("@e", e.Email);
        c.Parameters.AddWithValue("@r", e.Role);
        c.Parameters.AddWithValue("@m", (object?)e.ManagerId ?? DBNull.Value);
        c.ExecuteNonQuery();
        e.Id = (int)c.LastInsertedId;
        return e.Id;
    }

    public PortalEmployee GetEmployee(int id)
    {
        using var c = cmd("SELECT id, name, email, role, managerId FROM employee WHERE id = @id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapEmployee(r);
        throw new Exception("employee not found");
    }

    public List<PortalEmployee> GetEmployees()
    {
        var out_ = new List<PortalEmployee>();
        using var c = cmd("SELECT id, name, email, role, managerId FROM employee ORDER BY id");
        using var r = c.ExecuteReader();
        while (r.Read()) out_.Add(MapEmployee(r));
        return out_;
    }

    public void UpdateEmployee(PortalEmployee e)
    {
        using var c = cmd("UPDATE employee SET name=@n, email=@e, role=@r, managerId=@m WHERE id=@id");
        c.Parameters.AddWithValue("@n", e.Name);
        c.Parameters.AddWithValue("@e", e.Email);
        c.Parameters.AddWithValue("@r", e.Role);
        c.Parameters.AddWithValue("@m", (object?)e.ManagerId ?? DBNull.Value);
        c.Parameters.AddWithValue("@id", e.Id);
        c.ExecuteNonQuery();
    }

    public void DeleteEmployee(int id)
    {
        using var c = cmd("DELETE FROM employee WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    public int CountEmployees()
    {
        using var c = cmd("SELECT COUNT(id) FROM employee");
        return Convert.ToInt32(c.ExecuteScalar());
    }

    // periods
    public int InsertPeriod(PortalPeriod p)
    {
        using var c = cmd("INSERT INTO reviewPeriod (quarterLabel, startDate, endDate, isLocked) VALUES (@l, @s, @e, @k)");
        c.Parameters.AddWithValue("@l", p.QuarterLabel);
        c.Parameters.AddWithValue("@s", p.StartDate);
        c.Parameters.AddWithValue("@e", p.EndDate);
        c.Parameters.AddWithValue("@k", p.IsLocked);
        c.ExecuteNonQuery();
        p.Id = (int)c.LastInsertedId;
        return p.Id;
    }

    public PortalPeriod GetPeriod(int id)
    {
        using var c = cmd("SELECT id, quarterLabel, startDate, endDate, isLocked FROM reviewPeriod WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapPeriod(r);
        throw new Exception("period not found");
    }

    public List<PortalPeriod> GetPeriods()
    {
        var out_ = new List<PortalPeriod>();
        using var c = cmd("SELECT id, quarterLabel, startDate, endDate, isLocked FROM reviewPeriod ORDER BY id");
        using var r = c.ExecuteReader();
        while (r.Read()) out_.Add(MapPeriod(r));
        return out_;
    }

    public void UpdatePeriod(PortalPeriod p)
    {
        using var c = cmd("UPDATE reviewPeriod SET quarterLabel=@l, startDate=@s, endDate=@e, isLocked=@k WHERE id=@id");
        c.Parameters.AddWithValue("@l", p.QuarterLabel);
        c.Parameters.AddWithValue("@s", p.StartDate);
        c.Parameters.AddWithValue("@e", p.EndDate);
        c.Parameters.AddWithValue("@k", p.IsLocked);
        c.Parameters.AddWithValue("@id", p.Id);
        c.ExecuteNonQuery();
    }

    public void DeletePeriod(int id)
    {
        using var c = cmd("DELETE FROM reviewPeriod WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    // contributions
    public int InsertContribution(PortalContribution x)
    {
        using var c = cmd("INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId) VALUES (@d, @w, @e, @dt, @link, @p)");
        c.Parameters.AddWithValue("@d", x.DeveloperId);
        c.Parameters.AddWithValue("@w", x.WorkType);
        c.Parameters.AddWithValue("@e", x.Effort);
        c.Parameters.AddWithValue("@dt", x.WorkDate);
        c.Parameters.AddWithValue("@link", (object?)x.EvidenceLink ?? DBNull.Value);
        c.Parameters.AddWithValue("@p", x.PeriodId);
        c.ExecuteNonQuery();
        x.Id = (int)c.LastInsertedId;
        return x.Id;
    }

    public PortalContribution GetContribution(int id)
    {
        using var c = cmd("SELECT id, developerId, workType, effort, workDate, evidenceLink, periodId FROM contribution WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapContribution(r);
        throw new Exception("contribution not found");
    }

    public List<PortalContribution> GetContributions()
    {
        var out_ = new List<PortalContribution>();
        using var c = cmd("SELECT id, developerId, workType, effort, workDate, evidenceLink, periodId FROM contribution ORDER BY id");
        using var r = c.ExecuteReader();
        while (r.Read()) out_.Add(MapContribution(r));
        return out_;
    }

    public void UpdateContribution(PortalContribution x)
    {
        using var c = cmd("UPDATE contribution SET developerId=@d, workType=@w, effort=@e, workDate=@dt, evidenceLink=@link, periodId=@p WHERE id=@id");
        c.Parameters.AddWithValue("@d", x.DeveloperId);
        c.Parameters.AddWithValue("@w", x.WorkType);
        c.Parameters.AddWithValue("@e", x.Effort);
        c.Parameters.AddWithValue("@dt", x.WorkDate);
        c.Parameters.AddWithValue("@link", (object?)x.EvidenceLink ?? DBNull.Value);
        c.Parameters.AddWithValue("@p", x.PeriodId);
        c.Parameters.AddWithValue("@id", x.Id);
        c.ExecuteNonQuery();
    }

    public void DeleteContribution(int id)
    {
        using var c = cmd("DELETE FROM contribution WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    // reviews
    public int InsertReview(PortalReview r)
    {
        using var c = cmd("INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId) VALUES (@f, @t, @d, @c, @r, @p)");
        c.Parameters.AddWithValue("@f", r.FromEmployeeId);
        c.Parameters.AddWithValue("@t", r.ToEmployeeId);
        c.Parameters.AddWithValue("@d", r.Direction);
        c.Parameters.AddWithValue("@c", (object?)r.Comment ?? DBNull.Value);
        c.Parameters.AddWithValue("@r", r.Rating);
        c.Parameters.AddWithValue("@p", r.PeriodId);
        c.ExecuteNonQuery();
        r.Id = (int)c.LastInsertedId;
        return r.Id;
    }

    public PortalReview GetReview(int id)
    {
        using var c = cmd("SELECT id, fromEmployeeId, toEmployeeId, direction, comment, rating, periodId FROM review WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapReview(r);
        throw new Exception("review not found");
    }

    public List<PortalReview> GetReviews()
    {
        var out_ = new List<PortalReview>();
        using var c = cmd("SELECT id, fromEmployeeId, toEmployeeId, direction, comment, rating, periodId FROM review ORDER BY id");
        using var r = c.ExecuteReader();
        while (r.Read()) out_.Add(MapReview(r));
        return out_;
    }

    public void UpdateReview(PortalReview r)
    {
        using var c = cmd("UPDATE review SET fromEmployeeId=@f, toEmployeeId=@t, direction=@d, comment=@c, rating=@r, periodId=@p WHERE id=@id");
        c.Parameters.AddWithValue("@f", r.FromEmployeeId);
        c.Parameters.AddWithValue("@t", r.ToEmployeeId);
        c.Parameters.AddWithValue("@d", r.Direction);
        c.Parameters.AddWithValue("@c", (object?)r.Comment ?? DBNull.Value);
        c.Parameters.AddWithValue("@r", r.Rating);
        c.Parameters.AddWithValue("@p", r.PeriodId);
        c.Parameters.AddWithValue("@id", r.Id);
        c.ExecuteNonQuery();
    }

    public void DeleteReview(int id)
    {
        using var c = cmd("DELETE FROM review WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    // users
    public int InsertUser(PortalUser u)
    {
        using var c = cmd("INSERT INTO appUser (employeeId, username, passwordHash) VALUES (@e, @u, @h)");
        c.Parameters.AddWithValue("@e", u.EmployeeId);
        c.Parameters.AddWithValue("@u", u.Username);
        c.Parameters.AddWithValue("@h", u.PasswordHash);
        c.ExecuteNonQuery();
        u.Id = (int)c.LastInsertedId;
        return u.Id;
    }

    public PortalUser GetUser(int id)
    {
        using var c = cmd("SELECT id, employeeId, username, passwordHash FROM appUser WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapUser(r);
        throw new Exception("user not found");
    }

    public PortalUser? GetUserByUsername(string username)
    {
        using var c = cmd("SELECT id, employeeId, username, passwordHash FROM appUser WHERE username=@u");
        c.Parameters.AddWithValue("@u", username);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapUser(r);
        return null;
    }

    public void UpdateUser(PortalUser u)
    {
        using var c = cmd("UPDATE appUser SET employeeId=@e, username=@u, passwordHash=@h WHERE id=@id");
        c.Parameters.AddWithValue("@e", u.EmployeeId);
        c.Parameters.AddWithValue("@u", u.Username);
        c.Parameters.AddWithValue("@h", u.PasswordHash);
        c.Parameters.AddWithValue("@id", u.Id);
        c.ExecuteNonQuery();
    }

    public void DeleteUser(int id)
    {
        using var c = cmd("DELETE FROM appUser WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    static PortalEmployee MapEmployee(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Name = r.GetString(1),
        Email = r.GetString(2),
        Role = r.GetString(3),
        ManagerId = r.IsDBNull(4) ? null : r.GetInt32(4),
    };

    static PortalPeriod MapPeriod(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        QuarterLabel = r.GetString(1),
        StartDate = r.GetDateTime(2),
        EndDate = r.GetDateTime(3),
        IsLocked = r.GetBoolean(4),
    };

    static PortalContribution MapContribution(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        DeveloperId = r.GetInt32(1),
        WorkType = r.GetString(2),
        Effort = r.GetDecimal(3),
        WorkDate = r.GetDateTime(4),
        EvidenceLink = r.IsDBNull(5) ? null : r.GetString(5),
        PeriodId = r.GetInt32(6),
    };

    static PortalReview MapReview(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        FromEmployeeId = r.GetInt32(1),
        ToEmployeeId = r.GetInt32(2),
        Direction = r.GetString(3),
        Comment = r.IsDBNull(4) ? null : r.GetString(4),
        Rating = r.GetInt32(5),
        PeriodId = r.GetInt32(6),
    };

    static PortalUser MapUser(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        EmployeeId = r.GetInt32(1),
        Username = r.GetString(2),
        PasswordHash = r.GetString(3),
    };
}
