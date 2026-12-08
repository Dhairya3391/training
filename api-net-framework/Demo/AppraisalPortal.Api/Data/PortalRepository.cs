using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// MySQL-backed repository for the demo portal. Tables are created and seeded on
    /// startup; every read/write goes through MySqlConnector using the connection
    /// string "AppraisalPortal" from Web.config.
    /// </summary>
    public class PortalRepository
    {
        private readonly string _connectionString;

        public PortalRepository()
        {
            var setting = ConfigurationManager.ConnectionStrings["AppraisalPortal"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'AppraisalPortal' is missing. Add it to Web.config.");
            }
            _connectionString = setting.ConnectionString;
        }

        /// <summary>Synchronous entry point used by Application_Start.</summary>
        public void Initialize()
        {
            InitializeAsync().GetAwaiter().GetResult();
        }

        public async Task InitializeAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            {
                var tables = new[]
                {
                    @"
CREATE TABLE IF NOT EXISTS portal_users (
    Id INT NOT NULL AUTO_INCREMENT,
    Username VARCHAR(64) NOT NULL,
    DisplayName VARCHAR(128) NOT NULL,
    PasswordHash VARCHAR(256) NOT NULL,
    Role INT NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UX_portal_users_Username (Username)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4",
                    @"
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4",
                    @"
CREATE TABLE IF NOT EXISTS portal_reviews (
    Id INT NOT NULL AUTO_INCREMENT,
    FromUser VARCHAR(64) NOT NULL,
    ToUser VARCHAR(64) NOT NULL,
    Direction INT NOT NULL,
    Rating INT NOT NULL,
    Comment VARCHAR(1024) NULL,
    Period DATE NOT NULL,
    PRIMARY KEY (Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4"
                };

                foreach (var table in tables)
                {
                    await CreateTableAsync(connection, table, cancellationToken).ConfigureAwait(false);
                }

                if (await CountRowsAsync(connection, "portal_users", cancellationToken).ConfigureAwait(false) == 0)
                {
                    await SeedUsersAsync(connection, cancellationToken).ConfigureAwait(false);
                }

                if (await CountRowsAsync(connection, "portal_contributions", cancellationToken).ConfigureAwait(false) == 0)
                {
                    await SeedContributionsAsync(connection, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        public async Task<AppUser> FindUserByUsernameAsync(string username,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT Id, Username, DisplayName, PasswordHash, Role FROM portal_users WHERE Username = @username LIMIT 1";
                AddParameter(command, "@username", username);

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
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
            }
        }

        public async Task<List<Contribution>> GetContributionsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT Id, Developer, Type, Effort, WorkDate, Quarter, EvidenceLink
FROM portal_contributions
ORDER BY Id";

                var contributions = new List<Contribution>();
                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        contributions.Add(ReadContribution(reader));
                    }
                }
                return contributions;
            }
        }

        public async Task<Contribution> GetContributionAsync(int id,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT Id, Developer, Type, Effort, WorkDate, Quarter, EvidenceLink
FROM portal_contributions
WHERE Id = @id";
                AddParameter(command, "@id", id);

                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    return await reader.ReadAsync(cancellationToken).ConfigureAwait(false)
                        ? ReadContribution(reader)
                        : null;
                }
            }
        }

        public async Task<Contribution> AddContributionAsync(Contribution contribution,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
INSERT INTO portal_contributions (Developer, Type, Effort, WorkDate, Quarter, EvidenceLink)
VALUES (@developer, @type, @effort, @workDate, @quarter, @evidenceLink)";
                AddContributionParameters(command, contribution);

                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                contribution.Id = (int)command.LastInsertedId;
                return contribution;
            }
        }

        public async Task<Contribution> UpdateContributionAsync(int id, Contribution contribution,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
UPDATE portal_contributions
SET Developer = @developer,
    Type = @type,
    Effort = @effort,
    WorkDate = @workDate,
    Quarter = @quarter,
    EvidenceLink = @evidenceLink
WHERE Id = @id";
                AddParameter(command, "@id", id);
                AddContributionParameters(command, contribution);

                var affected = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                if (affected == 0)
                {
                    return null;
                }

                contribution.Id = id;
                return contribution;
            }
        }

        public async Task DeleteContributionAsync(int id,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM portal_contributions WHERE Id = @id";
                AddParameter(command, "@id", id);
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        public async Task<List<Review>> GetReviewsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT Id, FromUser, ToUser, Direction, Rating, Comment, Period FROM portal_reviews ORDER BY Id";

                var reviews = new List<Review>();
                using (var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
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
                }
                return reviews;
            }
        }

        public async Task<Review> AddReviewAsync(Review review,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            using (var connection = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
INSERT INTO portal_reviews (FromUser, ToUser, Direction, Rating, Comment, Period)
VALUES (@fromUser, @toUser, @direction, @rating, @comment, @period)";
                AddParameter(command, "@fromUser", review.FromUser);
                AddParameter(command, "@toUser", review.ToUser);
                AddParameter(command, "@direction", (int)review.Direction);
                AddParameter(command, "@rating", review.Rating);
                AddParameter(command, "@comment", (object)review.Comment ?? DBNull.Value);
                AddParameter(command, "@period", review.Period.Date);

                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                review.Id = (int)command.LastInsertedId;
                return review;
            }
        }

        private async Task<MySqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
        {
            var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return connection;
        }

        private static async Task CreateTableAsync(MySqlConnection connection, string sql,
            CancellationToken cancellationToken)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private static async Task<long> CountRowsAsync(MySqlConnection connection, string table,
            CancellationToken cancellationToken)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM " + table;
                return (long)(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0L);
            }
        }

        private static async Task SeedUsersAsync(MySqlConnection connection, CancellationToken cancellationToken)
        {
            var users = new[]
            {
                new { Username = "jr", DisplayName = "Ajay", Role = enmEmployeeRole.JuniorDeveloper },
                new { Username = "sr", DisplayName = "Sara", Role = enmEmployeeRole.SeniorDeveloper },
                new { Username = "tl", DisplayName = "Tanvi", Role = enmEmployeeRole.TeamLead },
                new { Username = "pl", DisplayName = "Priya", Role = enmEmployeeRole.ProjectLead }
            };

            foreach (var user in users)
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO portal_users (Username, DisplayName, PasswordHash, Role)
VALUES (@username, @displayName, @passwordHash, @role)";
                    AddParameter(command, "@username", user.Username);
                    AddParameter(command, "@displayName", user.DisplayName);
                    AddParameter(command, "@passwordHash", PasswordHasher.Create("pass123"));
                    AddParameter(command, "@role", (int)user.Role);
                    await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                }
            }
        }

        private static async Task SeedContributionsAsync(MySqlConnection connection,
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
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO portal_contributions (Id, Developer, Type, Effort, WorkDate, Quarter, EvidenceLink)
VALUES (@id, @developer, @type, @effort, @workDate, @quarter, @evidenceLink)";
                    AddParameter(command, "@id", contribution.Id);
                    AddContributionParameters(command, contribution);
                    await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                }
            }
        }

        private static void AddContributionParameters(MySqlCommand command, Contribution contribution)
        {
            AddParameter(command, "@developer", contribution.Developer);
            AddParameter(command, "@type", (int)contribution.Type);
            AddParameter(command, "@effort", contribution.Effort);
            AddParameter(command, "@workDate", contribution.WorkDate.Date);
            AddParameter(command, "@quarter", contribution.Quarter);
            AddParameter(command, "@evidenceLink", (object)contribution.EvidenceLink ?? DBNull.Value);
        }

        private static void AddParameter(MySqlCommand command, string name, object value)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        private static Contribution ReadContribution(DbDataReader reader)
        {
            return new Contribution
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
    }
}
