using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class VacationRepository : IGenericRepository<Vacation>
    {
        private readonly DatabaseContext _dbContext;

        public VacationRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private Vacation MapVacation(SqlDataReader reader)
        {
            var vacation = new Vacation
            {
                VacationID = reader.GetInt32(reader.GetOrdinal("VacationID")),
                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                VacationTypeID = reader.GetInt32(reader.GetOrdinal("VacationTypeID")),
                StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                StatusID = reader.GetInt32(reader.GetOrdinal("StatusID"))
            };

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("EmployeeName")))
                    vacation.EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("VacationTypeName")))
                    vacation.VacationTypeName = reader.GetString(reader.GetOrdinal("VacationTypeName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("StatusName")))
                    vacation.StatusName = reader.GetString(reader.GetOrdinal("StatusName"));
            }
            catch (IndexOutOfRangeException) { }

            return vacation;
        }

        public Vacation GetById(int id)
        {
            string query = "SELECT VacationID, EmployeeID, VacationTypeID, StartDate, EndDate, StatusID FROM Vacations WHERE VacationID = @VacationID";
            var parameters = new Dictionary<string, object> { { "@VacationID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapVacation).FirstOrDefault();
        }

        public async Task<Vacation> GetByIdAsync(int id)
        {
            string query = "SELECT VacationID, EmployeeID, VacationTypeID, StartDate, EndDate, StatusID FROM Vacations WHERE VacationID = @VacationID";
            var parameters = new Dictionary<string, object> { { "@VacationID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapVacation);
            return result.FirstOrDefault();
        }

        public List<Vacation> GetByFilters(DateTime? startDateFrom, DateTime? startDateTo)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    v.VacationID, v.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    v.VacationTypeID, vt.Name AS VacationTypeName,
                    v.StartDate, v.EndDate,
                    v.StatusID, vs.Name AS StatusName
                FROM Vacations v
                INNER JOIN Employees e ON v.EmployeeID = e.EmployeeID
                INNER JOIN VacationTypes vt ON v.VacationTypeID = vt.VacationTypeID
                INNER JOIN VacationStatuses vs ON v.StatusID = vs.StatusID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (startDateFrom.HasValue)
            {
                queryBuilder.Append(" AND v.StartDate >= @StartDateFrom");
                parameters.Add("@StartDateFrom", startDateFrom.Value);
            }
            if (startDateTo.HasValue)
            {
                queryBuilder.Append(" AND v.StartDate <= @StartDateTo");
                parameters.Add("@StartDateTo", startDateTo.Value);
            }

            return _dbContext.ExecuteQuery(queryBuilder.ToString(), parameters, MapVacation);
        }

        public async Task<List<Vacation>> GetByFiltersAsync(DateTime? startDateFrom, DateTime? startDateTo)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    v.VacationID, v.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    v.VacationTypeID, vt.Name AS VacationTypeName,
                    v.StartDate, v.EndDate,
                    v.StatusID, vs.Name AS StatusName
                FROM Vacations v
                INNER JOIN Employees e ON v.EmployeeID = e.EmployeeID
                INNER JOIN VacationTypes vt ON v.VacationTypeID = vt.VacationTypeID
                INNER JOIN VacationStatuses vs ON v.StatusID = vs.StatusID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (startDateFrom.HasValue)
            {
                queryBuilder.Append(" AND v.StartDate >= @StartDateFrom");
                parameters.Add("@StartDateFrom", startDateFrom.Value);
            }
            if (startDateTo.HasValue)
            {
                queryBuilder.Append(" AND v.StartDate <= @StartDateTo");
                parameters.Add("@StartDateTo", startDateTo.Value);
            }

            return await _dbContext.ExecuteQueryAsync(queryBuilder.ToString(), parameters, MapVacation);
        }

        /// <summary>
        /// Проверяет, есть ли пересечение отпуска с уже существующими записями для данного сотрудника.
        /// </summary>
        /// <param name="employeeId">ID сотрудника.</param>
        /// <param name="start">Дата начала нового отпуска.</param>
        /// <param name="end">Дата окончания нового отпуска.</param>
        /// <param name="excludeVacationId">ID текущего отпуска (для исключения самого себя при редактировании).</param>
        /// <returns>True, если есть пересечение; иначе False.</returns>
        public async Task<bool> HasOverlapAsync(int employeeId, DateTime start, DateTime end, int excludeVacationId)
        {
            // Логика пересечения: (StartA < EndB) AND (EndA > StartB)
            string query = @"
                SELECT COUNT(*) 
                FROM Vacations 
                WHERE EmployeeID = @EmployeeID 
                  AND VacationID != @ExcludeID
                  AND StartDate < @EndDate 
                  AND EndDate > @StartDate";

            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", employeeId },
                { "@ExcludeID", excludeVacationId },
                { "@StartDate", start },
                { "@EndDate", end }
            };

            object result = await _dbContext.ExecuteScalarAsync(query, parameters);
            return (result != null ? Convert.ToInt32(result) : 0) > 0;
        }

        public List<Vacation> GetAll()
        {
            return GetByFilters(null, null);
        }

        public async Task<List<Vacation>> GetAllAsync()
        {
            return await GetByFiltersAsync(null, null);
        }

        public int Add(Vacation entity)
        {
            string commandText = @"
                INSERT INTO Vacations (EmployeeID, VacationTypeID, StartDate, EndDate, StatusID)
                VALUES (@EmployeeID, @VacationTypeID, @StartDate, @EndDate, @StatusID);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@VacationTypeID", entity.VacationTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@StatusID", entity.StatusID }
            };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(Vacation entity)
        {
            string commandText = @"
                INSERT INTO Vacations (EmployeeID, VacationTypeID, StartDate, EndDate, StatusID)
                VALUES (@EmployeeID, @VacationTypeID, @StartDate, @EndDate, @StatusID);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@VacationTypeID", entity.VacationTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@StatusID", entity.StatusID }
            };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(Vacation entity)
        {
            string commandText = @"
                UPDATE Vacations SET
                    EmployeeID = @EmployeeID,
                    VacationTypeID = @VacationTypeID,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    StatusID = @StatusID
                WHERE VacationID = @VacationID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@VacationTypeID", entity.VacationTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@StatusID", entity.StatusID },
                { "@VacationID", entity.VacationID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(Vacation entity)
        {
            string commandText = @"
                UPDATE Vacations SET
                    EmployeeID = @EmployeeID,
                    VacationTypeID = @VacationTypeID,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    StatusID = @StatusID
                WHERE VacationID = @VacationID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@VacationTypeID", entity.VacationTypeID },
                { "@StartDate", entity.StartDate },
                { "@EndDate", entity.EndDate },
                { "@StatusID", entity.StatusID },
                { "@VacationID", entity.VacationID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM Vacations WHERE VacationID = @VacationID";
            var parameters = new Dictionary<string, object> { { "@VacationID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM Vacations WHERE VacationID = @VacationID";
            var parameters = new Dictionary<string, object> { { "@VacationID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}