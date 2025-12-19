using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class EmploymentHistoryRepository : IGenericRepository<EmploymentHistory>
    {
        private readonly DatabaseContext _dbContext;

        public EmploymentHistoryRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private EmploymentHistory MapEmploymentHistory(SqlDataReader reader)
        {
            var history = new EmploymentHistory
            {
                RecordID = reader.GetInt32(reader.GetOrdinal("RecordID")),
                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                BookNumber = reader.GetString(reader.GetOrdinal("BookNumber")),
                Organization = reader.GetString(reader.GetOrdinal("Organization")),
                PositionHeld = reader.GetString(reader.GetOrdinal("PositionHeld")),
                StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                EndDate = reader.IsDBNull(reader.GetOrdinal("EndDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("EndDate")),
                RecordTypeID = reader.GetInt32(reader.GetOrdinal("RecordTypeID")),
                Details = reader.IsDBNull(reader.GetOrdinal("Details")) ? null : reader.GetString(reader.GetOrdinal("Details"))
            };

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("EmployeeName")))
                    history.EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("RecordTypeName")))
                    history.RecordTypeName = reader.GetString(reader.GetOrdinal("RecordTypeName"));
            }
            catch (IndexOutOfRangeException) { }

            return history;
        }

        public EmploymentHistory GetById(int id)
        {
            string query = "SELECT RecordID, EmployeeID, BookNumber, Organization, PositionHeld, StartDate, EndDate, RecordTypeID, Details FROM EmploymentHistory WHERE RecordID = @RecordID";
            var parameters = new Dictionary<string, object> { { "@RecordID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapEmploymentHistory).FirstOrDefault();
        }

        public async Task<EmploymentHistory> GetByIdAsync(int id)
        {
            string query = "SELECT RecordID, EmployeeID, BookNumber, Organization, PositionHeld, StartDate, EndDate, RecordTypeID, Details FROM EmploymentHistory WHERE RecordID = @RecordID";
            var parameters = new Dictionary<string, object> { { "@RecordID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapEmploymentHistory);
            return result.FirstOrDefault();
        }

        public List<EmploymentHistory> GetByFilters(string organization, string positionHeld, DateTime? startDateFrom, DateTime? startDateTo)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    eh.RecordID, eh.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    eh.BookNumber, eh.Organization, eh.PositionHeld,
                    eh.StartDate, eh.EndDate,
                    eh.RecordTypeID, rt.Name AS RecordTypeName,
                    eh.Details
                FROM EmploymentHistory eh
                INNER JOIN Employees e ON eh.EmployeeID = e.EmployeeID
                INNER JOIN RecordTypes rt ON eh.RecordTypeID = rt.RecordTypeID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(organization))
            {
                queryBuilder.Append(" AND eh.Organization LIKE @Organization");
                parameters.Add("@Organization", $"%{organization}%");
            }
            if (!string.IsNullOrWhiteSpace(positionHeld))
            {
                queryBuilder.Append(" AND eh.PositionHeld LIKE @PositionHeld");
                parameters.Add("@PositionHeld", $"%{positionHeld}%");
            }
            if (startDateFrom.HasValue)
            {
                queryBuilder.Append(" AND eh.StartDate >= @StartDateFrom");
                parameters.Add("@StartDateFrom", startDateFrom.Value);
            }
            if (startDateTo.HasValue)
            {
                queryBuilder.Append(" AND eh.StartDate <= @StartDateTo");
                parameters.Add("@StartDateTo", startDateTo.Value);
            }

            return _dbContext.ExecuteQuery(queryBuilder.ToString(), parameters, MapEmploymentHistory);
        }

        public async Task<List<EmploymentHistory>> GetByFiltersAsync(string organization, string positionHeld, DateTime? startDateFrom, DateTime? startDateTo)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    eh.RecordID, eh.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    eh.BookNumber, eh.Organization, eh.PositionHeld,
                    eh.StartDate, eh.EndDate,
                    eh.RecordTypeID, rt.Name AS RecordTypeName,
                    eh.Details
                FROM EmploymentHistory eh
                INNER JOIN Employees e ON eh.EmployeeID = e.EmployeeID
                INNER JOIN RecordTypes rt ON eh.RecordTypeID = rt.RecordTypeID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(organization))
            {
                queryBuilder.Append(" AND eh.Organization LIKE @Organization");
                parameters.Add("@Organization", $"%{organization}%");
            }
            if (!string.IsNullOrWhiteSpace(positionHeld))
            {
                queryBuilder.Append(" AND eh.PositionHeld LIKE @PositionHeld");
                parameters.Add("@PositionHeld", $"%{positionHeld}%");
            }
            if (startDateFrom.HasValue)
            {
                queryBuilder.Append(" AND eh.StartDate >= @StartDateFrom");
                parameters.Add("@StartDateFrom", startDateFrom.Value);
            }
            if (startDateTo.HasValue)
            {
                queryBuilder.Append(" AND eh.StartDate <= @StartDateTo");
                parameters.Add("@StartDateTo", startDateTo.Value);
            }

            return await _dbContext.ExecuteQueryAsync(queryBuilder.ToString(), parameters, MapEmploymentHistory);
        }

        public List<EmploymentHistory> GetAll()
        {
            return GetByFilters(null, null, null, null);
        }

        public async Task<List<EmploymentHistory>> GetAllAsync()
        {
            return await GetByFiltersAsync(null, null, null, null);
        }

        public int Add(EmploymentHistory entity)
        {
            string commandText = @"
                INSERT INTO EmploymentHistory (EmployeeID, BookNumber, Organization, PositionHeld, StartDate, EndDate, RecordTypeID, Details)
                VALUES (@EmployeeID, @BookNumber, @Organization, @PositionHeld, @StartDate, @EndDate, @RecordTypeID, @Details);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@BookNumber", entity.BookNumber },
                { "@Organization", entity.Organization },
                { "@PositionHeld", entity.PositionHeld },
                { "@StartDate", entity.StartDate },
                { "@EndDate", (object)entity.EndDate ?? DBNull.Value },
                { "@RecordTypeID", entity.RecordTypeID },
                { "@Details", (object)entity.Details ?? DBNull.Value }
            };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(EmploymentHistory entity)
        {
            string commandText = @"
                INSERT INTO EmploymentHistory (EmployeeID, BookNumber, Organization, PositionHeld, StartDate, EndDate, RecordTypeID, Details)
                VALUES (@EmployeeID, @BookNumber, @Organization, @PositionHeld, @StartDate, @EndDate, @RecordTypeID, @Details);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@BookNumber", entity.BookNumber },
                { "@Organization", entity.Organization },
                { "@PositionHeld", entity.PositionHeld },
                { "@StartDate", entity.StartDate },
                { "@EndDate", (object)entity.EndDate ?? DBNull.Value },
                { "@RecordTypeID", entity.RecordTypeID },
                { "@Details", (object)entity.Details ?? DBNull.Value }
            };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(EmploymentHistory entity)
        {
            string commandText = @"
                UPDATE EmploymentHistory SET
                    EmployeeID = @EmployeeID,
                    BookNumber = @BookNumber,
                    Organization = @Organization,
                    PositionHeld = @PositionHeld,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    RecordTypeID = @RecordTypeID,
                    Details = @Details
                WHERE RecordID = @RecordID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@BookNumber", entity.BookNumber },
                { "@Organization", entity.Organization },
                { "@PositionHeld", entity.PositionHeld },
                { "@StartDate", entity.StartDate },
                { "@EndDate", (object)entity.EndDate ?? DBNull.Value },
                { "@RecordTypeID", entity.RecordTypeID },
                { "@Details", (object)entity.Details ?? DBNull.Value },
                { "@RecordID", entity.RecordID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(EmploymentHistory entity)
        {
            string commandText = @"
                UPDATE EmploymentHistory SET
                    EmployeeID = @EmployeeID,
                    BookNumber = @BookNumber,
                    Organization = @Organization,
                    PositionHeld = @PositionHeld,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    RecordTypeID = @RecordTypeID,
                    Details = @Details
                WHERE RecordID = @RecordID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@BookNumber", entity.BookNumber },
                { "@Organization", entity.Organization },
                { "@PositionHeld", entity.PositionHeld },
                { "@StartDate", entity.StartDate },
                { "@EndDate", (object)entity.EndDate ?? DBNull.Value },
                { "@RecordTypeID", entity.RecordTypeID },
                { "@Details", (object)entity.Details ?? DBNull.Value },
                { "@RecordID", entity.RecordID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM EmploymentHistory WHERE RecordID = @RecordID";
            var parameters = new Dictionary<string, object> { { "@RecordID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM EmploymentHistory WHERE RecordID = @RecordID";
            var parameters = new Dictionary<string, object> { { "@RecordID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}