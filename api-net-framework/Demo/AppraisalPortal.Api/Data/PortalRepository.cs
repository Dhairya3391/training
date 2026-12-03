using MySqlConnector;

namespace AppraisalPortal.Api;

/// <summary>
/// MySQL-backed repository for the demo portal. Tables are created and seeded on
/// startup; every read/write goes through MySqlConnector and the connection string
/// named "AppraisalPortal".
/// </summary>
public class PortalRepository(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString("AppraisalPortal")
        ?? throw new InvalidOperationException(
            "Connection string 'AppraisalPortal' is missing. Add it to appsettings.json or user secrets.");

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        await CreateTableAsync(
            connection,
            """
            CREATE TABLE IF NOT EXISTS portal_users (
                Id INT NOT NULL AUTO_INCREMENT,
                Username VARCHAR(64) NOT NULL,
                DisplayName VARCHAR(128) NOT NULL,
                PasswordHash VARCHAR(256) NOT NULL,
                Role INT NOT NULL,
                PRIMARY KEY (Id),
                UNIQUE KEY UX_portal_users_Username (Username)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """,
            cancellationToken);

        await CreateTableAsync(
            connection,
            """
            CREATE TABLE IF NOT EXISTS portal_contributions (
                Id INT NOT NULL AUTO_INCREMENT,
                Developer VARCHAR(64) NOT NULL,
                Type INT NOT NULL,
                Effort DECIMAL(9,2) NOT NULL,
                WorkDate DATE NOT NULL,
                Quarter VARCHAR(4) NOT NULL,
                EvidenceLink VARCHAR(512) NULL,
                PRIMARY KEY (Id),
                KEY IX_portal_contributions_Developer (Developer),
                KEY IX_portal_contributions_Quarter (Quarter)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """,
            cancellationToken);

        await CreateTableAsync(
            connection,
            """
            CREATE TABLE IF NOT EXISTS portal_reviews (
                Id INT NOT NULL AUTO_INCREMENT,
                FromUser VARCHAR(64) NOT NULL,
                ToUser VARCHAR(64) NOT NULL,
                Direction INT NOT NULL,
                Rating INT NOT NULL,
                Comment VARCHAR(1024) NULL,
                Period DATE NOT NULL,
                PRIMARY KEY (Id)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
            """,
            cancellationToken);

        if (await CountRowsAsync(connection, "portal_users", cancellationToken) == 0)
        {
            await SeedUsersAsync(connection, cancellationToken);
        }

        if (await CountRowsAsync(connection, "portal_contributions", cancellationToken) == 0)
        {
            await SeedContributionsAsync(connection, cancellationToken);
        }
    }

    public async Task<AppUser?> FindUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT Id, Username, DisplayName, PasswordHash, Role FROM portal_users WHERE Username = @username LIMIT 1";
        command.Parameters.AddWithValue("@username", username);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new AppUser
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            DisplayName = reader.GetString(2),
            PasswordHash = reader.GetString(3),
            Role = (enmEmployeeRole)reader.GetInt32(4)
        };
    }

    public async Task<List<Contribution>> GetContributionsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT Id, Developer, Type, Effort, WorkDate, Quarter, EvidenceLink
            FROM portal_contributions
            ORDER BY Id
            """;

        var contributions = new List<Contribution>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            contributions.Add(ReadContribution(reader));
        }

        return contributions;
    }

    public async Task<Contribution?> GetContributionAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT Id, Developer, Type, Effort, WorkDate, Quarter, EvidenceLink
            FROM portal_contributions
            WHERE Id = @id
            """;
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadContribution(reader) : null;
    }

    public async Task<Contribution> AddContributionAsync(
        Contribution contribution,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO portal_contributions (Developer, Type, Effort, WorkDate, Quarter, EvidenceLink)
            VALUES (@developer, @type, @effort, @workDate, @quarter, @evidenceLink)
            """;
        AddContributionParameters(command, contribution);

        await command.ExecuteNonQueryAsync(cancellationToken);
        contribution.Id = (int)command.LastInsertedId;
        return contribution;
    }

    public async Task<Contribution?> UpdateContributionAsync(
        int id,
        Contribution contribution,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE portal_contributions
            SET Developer = @developer,
                Type = @type,
                Effort = @effort,
                WorkDate = @workDate,
                Quarter = @quarter,
                EvidenceLink = @evidenceLink
            WHERE Id = @id
            """;
        command.Parameters.AddWithValue("@id", id);
        AddContributionParameters(command, contribution);

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        if (affected == 0)
        {
            return null;
        }

        contribution.Id = id;
        return contribution;
    }

    public async Task DeleteContributionAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM portal_contributions WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<List<Review>> GetReviewsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT Id, FromUser, ToUser, Direction, Rating, Comment, Period FROM portal_reviews ORDER BY Id";

        var reviews = new List<Review>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            reviews.Add(new Review
            {
                Id = reader.GetInt32(0),
                FromUser = reader.GetString(1),
                ToUser = reader.GetString(2),
                Direction = (enmReviewDirection)reader.GetInt32(3),
                Rating = reader.GetInt32(4),
                Comment = reader.IsDBNull(5) ? null : reader.GetString(5),
                Period = reader.GetDateTime(6)
            });
        }

        return reviews;
    }

    public async Task<Review> AddReviewAsync(Review review, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO portal_reviews (FromUser, ToUser, Direction, Rating, Comment, Period)
            VALUES (@fromUser, @toUser, @direction, @rating, @comment, @period)
            """;
        command.Parameters.AddWithValue("@fromUser", review.FromUser);
        command.Parameters.AddWithValue("@toUser", review.ToUser);
        command.Parameters.AddWithValue("@direction", (int)review.Direction);
        command.Parameters.AddWithValue("@rating", review.Rating);
        command.Parameters.AddWithValue("@comment", (object?)review.Comment ?? DBNull.Value);
        command.Parameters.AddWithValue("@period", review.Period.Date);

        await command.ExecuteNonQueryAsync(cancellationToken);
        review.Id = (int)command.LastInsertedId;
        return review;
    }

    private async Task<MySqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static async Task CreateTableAsync(
        MySqlConnection connection,
        string sql,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task<long> CountRowsAsync(
        MySqlConnection connection,
        string table,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {table}";
        return (long)(await command.ExecuteScalarAsync(cancellationToken) ?? 0L);
    }

    private static async Task SeedUsersAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        var users = new[]
        {
            (Username: "jr", DisplayName: "Ajay", Role: enmEmployeeRole.JuniorDeveloper),
            (Username: "sr", DisplayName: "Sara", Role: enmEmployeeRole.SeniorDeveloper),
            (Username: "tl", DisplayName: "Tanvi", Role: enmEmployeeRole.TeamLead),
            (Username: "pl", DisplayName: "Priya", Role: enmEmployeeRole.ProjectLead)
        };

        foreach (var user in users)
        {
            await using var command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO portal_users (Username, DisplayName, PasswordHash, Role)
                VALUES (@username, @displayName, @passwordHash, @role)
                """;
            command.Parameters.AddWithValue("@username", user.Username);
            command.Parameters.AddWithValue("@displayName", user.DisplayName);
            command.Parameters.AddWithValue("@passwordHash", PasswordHasher.Create("pass123"));
            command.Parameters.AddWithValue("@role", (int)user.Role);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task SeedContributionsAsync(
        MySqlConnection connection,
        CancellationToken cancellationToken)
    {
        var contributions = new[]
        {
            new Contribution
            {
                Id = 1,
                Developer = "ajay",
                Type = enmContributionType.Development,
                Effort = 2.5m,
                WorkDate = new DateTime(2026, 5, 12),
                Quarter = QuarterHelper.ToQuarter(new DateTime(2026, 5, 12)),
                EvidenceLink = "https://example.com/evidence/1"
            },
            new Contribution
            {
                Id = 2,
                Developer = "ajay",
                Type = enmContributionType.CodeReview,
                Effort = 1.0m,
                WorkDate = new DateTime(2026, 6, 3),
                Quarter = QuarterHelper.ToQuarter(new DateTime(2026, 6, 3)),
                EvidenceLink = "https://example.com/evidence/2"
            }
        };

        foreach (var contribution in contributions)
        {
            await using var command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO portal_contributions (Id, Developer, Type, Effort, WorkDate, Quarter, EvidenceLink)
                VALUES (@id, @developer, @type, @effort, @workDate, @quarter, @evidenceLink)
                """;
            command.Parameters.AddWithValue("@id", contribution.Id);
            AddContributionParameters(command, contribution);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static void AddContributionParameters(MySqlCommand command, Contribution contribution)
    {
        command.Parameters.AddWithValue("@developer", contribution.Developer);
        command.Parameters.AddWithValue("@type", (int)contribution.Type);
        command.Parameters.AddWithValue("@effort", contribution.Effort);
        command.Parameters.AddWithValue("@workDate", contribution.WorkDate.Date);
        command.Parameters.AddWithValue("@quarter", contribution.Quarter);
        command.Parameters.AddWithValue("@evidenceLink", (object?)contribution.EvidenceLink ?? DBNull.Value);
    }

    private static Contribution ReadContribution(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Developer = reader.GetString(1),
        Type = (enmContributionType)reader.GetInt32(2),
        Effort = reader.GetDecimal(3),
        WorkDate = reader.GetDateTime(4),
        Quarter = reader.GetString(5),
        EvidenceLink = reader.IsDBNull(6) ? null : reader.GetString(6)
    };
}
