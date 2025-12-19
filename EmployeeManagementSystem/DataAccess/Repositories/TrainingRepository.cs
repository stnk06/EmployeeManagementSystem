using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class TrainingRepository : IGenericRepository<Training>
    {
        private readonly DatabaseContext _dbContext;

        public TrainingRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private Training MapTraining(SqlDataReader reader)
        {
            var training = new Training
            {
                TrainingID = reader.GetInt32(reader.GetOrdinal("TrainingID")),
                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                TrainingTypeID = reader.GetInt32(reader.GetOrdinal("TrainingTypeID")),
                StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Result = reader.IsDBNull(reader.GetOrdinal("Result")) ? null : reader.GetString(reader.GetOrdinal("Result"))
            };

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("EmployeeName")))
                    training.EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("TrainingTypeName")))
                    training.TrainingTypeName = reader.GetString(reader.GetOrdinal("TrainingTypeName"));
            }
            catch (IndexOutOfRangeException) { }

            return training;
        }

        public Training GetById(int id)
        {
            string query = "SELECT TrainingID, EmployeeID, TrainingTypeID, StartDate, EndDate, Description, Result FROM Training WHERE TrainingID = @TrainingID";
            var parameters = new Dictionary<string, object> { { "@TrainingID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapTraining).FirstOrDefault();
        }

        public async Task<Training> GetByIdAsync(int id)
        {
            string query = "SELECT TrainingID, EmployeeID, TrainingTypeID, StartDate, EndDate, Description, Result FROM Training WHERE TrainingID = @TrainingID";
            var parameters = new Dictionary<string, object> { { "@TrainingID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapTraining);
            return result.FirstOrDefault();
        }

        public List<Training> GetByFilters(DateTime? startDateFrom, DateTime? startDateTo, string result)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    t.TrainingID, t.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    t.TrainingTypeID, tt.Name AS TrainingTypeName,
                    t.StartDate, t.EndDate, t.Description, t.Result
                FROM Training t
                INNER JOIN Employees e ON t.EmployeeID = e.EmployeeID
                INNER JOIN TrainingTypes tt ON t.TrainingTypeID = tt.TrainingTypeID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (startDateFrom.HasValue)
            {
                queryBuilder.Append(" AND t.StartDate >= @StartDateFrom");
                parameters.Add("@StartDateFrom", startDateFrom.Value);
            }
            if (startDateTo.HasValue)
            {
                queryBuilder.Append(" AND t.StartDate <= @StartDateTo");
                parameters.Add("@StartDateTo", startDateTo.Value);
            }
            if (!string.IsNullOrWhiteSpace(result))
            {
                queryBuilder.Append(" AND t.Result LIKE @Result");
                parameters.Add("@Result", $"%{result}%");
            }

            return _dbContext.ExecuteQuery(queryBuilder.ToString(), parameters, MapTraining);
        }

        public async Task<List<Training>> GetByFiltersAsync(DateTime? startDateFrom, DateTime? startDateTo, string result)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    t.TrainingID, t.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    t.TrainingTypeID, tt.Name AS TrainingTypeName,
                    t.StartDate, t.EndDate, t.Description, t.Result
                FROM Training t
                INNER JOIN Employees e ON t.EmployeeID = e.EmployeeID
                INNER JOIN TrainingTypes tt ON t.TrainingTypeID = tt.TrainingTypeID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (startDateFrom.HasValue)
            {
                queryBuilder.Append(" AND t.StartDate >= @StartDateFrom");
                parameters.Add("@StartDateFrom", startDateFrom.Value);
            }
            if (startDateTo.HasValue)
            {
                queryBuilder.Append(" AND t.StartDate <= @StartDateTo");
                parameters.Add("@StartDateTo", startDateTo.Value);
            }
            if (!string.IsNullOrWhiteSpace(result))
            {
                queryBuilder.Append(" AND t.Result LIKE @Result");
                parameters.Add("@Result", $"%{result}%");
            }

            return await _dbContext.ExecuteQueryAsync(queryBuilder.ToString(), parameters, MapTraining);
        }

        public List<Training> GetAll()
        {
            return GetByFilters(null, null, null);
        }

        public async Task<List<Training>> GetAllAsync()
        {
            return await GetByFiltersAsync(null, null, null);
        }

        public int Add(Training entity)
        {
            string commandText = @"
                INSERT INTO Training (EmployeeID, TrainingTypeID, StartDate, EndDate, Description, Result)
                VALUES (@EmployeeID, @TrainingTypeID, @StartDate, @EndDate, @Description, @Result);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@TrainingTypeID", entity.TrainingTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@Description", (object)entity.Description ?? DBNull.Value },
                { "@Result", (object)entity.Result ?? DBNull.Value }
            };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(Training entity)
        {
            string commandText = @"
                INSERT INTO Training (EmployeeID, TrainingTypeID, StartDate, EndDate, Description, Result)
                VALUES (@EmployeeID, @TrainingTypeID, @StartDate, @EndDate, @Description, @Result);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@TrainingTypeID", entity.TrainingTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@Description", (object)entity.Description ?? DBNull.Value },
                { "@Result", (object)entity.Result ?? DBNull.Value }
            };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(Training entity)
        {
            string commandText = @"
                UPDATE Training SET
                    EmployeeID = @EmployeeID,
                    TrainingTypeID = @TrainingTypeID,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    Description = @Description,
                    Result = @Result
                WHERE TrainingID = @TrainingID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@TrainingTypeID", entity.TrainingTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@Description", (object)entity.Description ?? DBNull.Value },
                { "@Result", (object)entity.Result ?? DBNull.Value },
                { "@TrainingID", entity.TrainingID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(Training entity)
        {
            string commandText = @"
                UPDATE Training SET
                    EmployeeID = @EmployeeID,
                    TrainingTypeID = @TrainingTypeID,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    Description = @Description,
                    Result = @Result
                WHERE TrainingID = @TrainingID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@TrainingTypeID", entity.TrainingTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@Description", (object)entity.Description ?? DBNull.Value },
                { "@Result", (object)entity.Result ?? DBNull.Value },
                { "@TrainingID", entity.TrainingID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM Training WHERE TrainingID = @TrainingID";
            var parameters = new Dictionary<string, object> { { "@TrainingID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM Training WHERE TrainingID = @TrainingID";
            var parameters = new Dictionary<string, object> { { "@TrainingID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}