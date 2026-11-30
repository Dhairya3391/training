// DbContext-style wrapper over OrmLite. One connection, typed CRUD per
// entity, transactions, raw SQL. This is the only file that talks to
// the database directly.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using ServiceStack.Data;
using System.Data;

public class PortalContext : IDisposable
{
    #region Private Members

    private readonly IDbConnectionFactory _factory;
    private IDbConnection? _db;

    #endregion

    #region Constructors

    public PortalContext(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    #endregion

    #region Public Properties

    public IDbConnection Db
    {
        get
        {
            if (_db == null)
            {
                _db = _factory.OpenDbConnection();
            }
            return _db;
        }
    }

    #endregion

    #region Public Methods

    public void EnsureSchema()
    {
        Db.CreateTableIfNotExists<PortalEmployee>();
        Db.CreateTableIfNotExists<PortalPeriod>();
        Db.CreateTableIfNotExists<PortalContribution>();
        Db.CreateTableIfNotExists<PortalReview>();
        Db.CreateTableIfNotExists<PortalUser>();
    }

    // Drop order matters: child tables first, parents last.
    public void ResetSchema()
    {
        Db.DropAndCreateTable<PortalUser>();
        Db.DropAndCreateTable<PortalContribution>();
        Db.DropAndCreateTable<PortalReview>();
        Db.DropAndCreateTable<PortalPeriod>();
        Db.DropAndCreateTable<PortalEmployee>();
    }

    // ---- Employee ----

    public PortalEmployee InsertEmployee(PortalEmployee e)
    {
        long id = Db.Insert(e, selectIdentity: true);
        e.Id = (int)id;
        return e;
    }

    public PortalEmployee? GetEmployee(int id)
    {
        return Db.SingleById<PortalEmployee>(id);
    }

    public List<PortalEmployee> GetEmployees()
    {
        return Db.Select<PortalEmployee>();
    }

    public void UpdateEmployee(PortalEmployee e)
    {
        Db.Update(e);
    }

    public void DeleteEmployee(int id)
    {
        Db.DeleteById<PortalEmployee>(id);
    }

    // ---- Period ----

    public PortalPeriod InsertPeriod(PortalPeriod p)
    {
        long id = Db.Insert(p, selectIdentity: true);
        p.Id = (int)id;
        return p;
    }

    public PortalPeriod? GetPeriod(int id)
    {
        return Db.SingleById<PortalPeriod>(id);
    }

    public List<PortalPeriod> GetPeriods()
    {
        return Db.Select<PortalPeriod>();
    }

    public void UpdatePeriod(PortalPeriod p)
    {
        Db.Update(p);
    }

    public void DeletePeriod(int id)
    {
        Db.DeleteById<PortalPeriod>(id);
    }

    // ---- Contribution ----

    public PortalContribution InsertContribution(PortalContribution c)
    {
        var period = GetPeriod(c.PeriodId);
        if (period == null)
        {
            throw new EntityNotFoundException("quarter", c.PeriodId);
        }
        if (period.IsLocked)
        {
            throw new QuarterLockedException(period.QuarterLabel);
        }
        long id = Db.Insert(c, selectIdentity: true);
        c.Id = (int)id;
        return c;
    }

    public PortalContribution? GetContribution(int id)
    {
        return Db.SingleById<PortalContribution>(id);
    }

    public List<PortalContribution> GetContributions()
    {
        return Db.Select<PortalContribution>();
    }

    public List<PortalContribution> GetContributionsByPeriod(int periodId)
    {
        return Db.Select<PortalContribution>(c => c.PeriodId == periodId);
    }

    public List<PortalContribution> GetContributionsByDeveloper(int developerId)
    {
        return Db.Select<PortalContribution>(c => c.DeveloperId == developerId);
    }

    public void UpdateContribution(PortalContribution c)
    {
        Db.Update(c);
    }

    public void DeleteContribution(int id)
    {
        Db.DeleteById<PortalContribution>(id);
    }

    // ---- Review ----

    public PortalReview InsertReview(PortalReview r)
    {
        if (r.Rating < 1 || r.Rating > 5)
        {
            throw new ValidationException("rating must be 1-5");
        }
        var period = GetPeriod(r.PeriodId);
        if (period == null)
        {
            throw new EntityNotFoundException("quarter", r.PeriodId);
        }
        if (period.IsLocked)
        {
            throw new QuarterLockedException(period.QuarterLabel);
        }
        long id = Db.Insert(r, selectIdentity: true);
        r.Id = (int)id;
        return r;
    }

    public PortalReview? GetReview(int id)
    {
        return Db.SingleById<PortalReview>(id);
    }

    public List<PortalReview> GetReviews()
    {
        return Db.Select<PortalReview>();
    }

    public List<PortalReview> GetReviewsByPeriod(int periodId)
    {
        return Db.Select<PortalReview>(r => r.PeriodId == periodId);
    }

    public List<PortalReview> GetReviewsForEmployee(int toEmployeeId)
    {
        return Db.Select<PortalReview>(r => r.ToEmployeeId == toEmployeeId);
    }

    public void UpdateReview(PortalReview r)
    {
        Db.Update(r);
    }

    public void DeleteReview(int id)
    {
        Db.DeleteById<PortalReview>(id);
    }

    // ---- User ----

    public PortalUser InsertUser(PortalUser u)
    {
        long id = Db.Insert(u, selectIdentity: true);
        u.Id = (int)id;
        return u;
    }

    public PortalUser? GetUser(int id)
    {
        return Db.SingleById<PortalUser>(id);
    }

    public List<PortalUser> GetUsers()
    {
        return Db.Select<PortalUser>();
    }

    public PortalUser? GetUserByUsername(string username)
    {
        return Db.Single<PortalUser>(u => u.Username == username);
    }

    public void UpdateUser(PortalUser u)
    {
        Db.Update(u);
    }

    public void DeleteUser(int id)
    {
        Db.DeleteById<PortalUser>(id);
    }

    // ---- Raw SQL ----

    public List<Dictionary<string, object>> SqlList(string sql)
    {
        return Db.SqlList<Dictionary<string, object>>(sql);
    }

    public T SqlScalar<T>(string sql)
    {
        return Db.SqlScalar<T>(sql);
    }

    public int ExecuteSql(string sql)
    {
        return Db.ExecuteSql(sql);
    }

    // ---- Transactions ----

    public void RunInTransaction(Action<PortalContext> action)
    {
        using (IDbTransaction tx = Db.OpenTransaction())
        {
            try
            {
                action(this);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }

    public void Dispose()
    {
        if (_db != null)
        {
            _db.Dispose();
            _db = null;
        }
    }

    #endregion
}
