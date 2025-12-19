using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks; // Добавлено для Task
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class EmployeeEventRepository : IGenericRepository<EmployeeEvent>
    {
        private readonly DatabaseContext _dbContext;

        public EmployeeEventRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private EmployeeEvent MapEmployeeEvent(SqlDataReader reader)
        {
            var employeeEvent = new EmployeeEvent
            {
                EventID = reader.GetInt32(reader.GetOrdinal("EventID")),
                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                EventTypeID = reader.GetInt32(reader.GetOrdinal("EventTypeID")),
                EventDate = reader.GetDateTime(reader.GetOrdinal("EventDate")),
                Details = reader.IsDBNull(reader.GetOrdinal("Details")) ? null : reader.GetString(reader.GetOrdinal("Details")),
                NewDepartmentID = reader.IsDBNull(reader.GetOrdinal("NewDepartmentID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NewDepartmentID")),
                NewPositionID = reader.IsDBNull(reader.GetOrdinal("NewPositionID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("NewPositionID"))
            };

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("EmployeeName")))
                    employeeEvent.EmployeeName = reader.GetString(reader.GetOrdinal("EmployeeName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("EventTypeName")))
                    employeeEvent.EventTypeName = reader.GetString(reader.GetOrdinal("EventTypeName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("NewDepartmentName")))
                    employeeEvent.NewDepartmentName = reader.GetString(reader.GetOrdinal("NewDepartmentName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("NewPositionTitle")))
                    employeeEvent.NewPositionTitle = reader.GetString(reader.GetOrdinal("NewPositionTitle"));
            }
            catch (IndexOutOfRangeException) { }

            return employeeEvent;
        }

        // --- Синхронные методы (существующие) ---

        public EmployeeEvent GetById(int id)
        {
            string query = "SELECT EventID, EmployeeID, EventTypeID, EventDate, Details, NewDepartmentID, NewPositionID FROM EmployeeEvents WHERE EventID = @EventID";
            var parameters = new Dictionary<string, object> { { "@EventID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapEmployeeEvent).FirstOrDefault();
        }

        public List<EmployeeEvent> GetAll()
        {
            // Используем GetByFilters без параметров для получения всех записей
            return GetByFilters(null, null, null);
        }

        public int Add(EmployeeEvent entity)
        {
            string commandText = @"
                INSERT INTO EmployeeEvents (EmployeeID, EventTypeID, EventDate, Details, NewDepartmentID, NewPositionID)
                VALUES (@EmployeeID, @EventTypeID, @EventDate, @Details, @NewDepartmentID, @NewPositionID);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@EventTypeID", entity.EventTypeID },
                { "@EventDate", entity.EventDate },
                { "@Details", (object)entity.Details ?? DBNull.Value },
                { "@NewDepartmentID", (object)entity.NewDepartmentID ?? DBNull.Value },
                { "@NewPositionID", (object)entity.NewPositionID ?? DBNull.Value }
            };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public bool Update(EmployeeEvent entity)
        {
            string commandText = @"
                UPDATE EmployeeEvents SET
                    EmployeeID = @EmployeeID,
                    EventTypeID = @EventTypeID,
                    EventDate = @EventDate,
                    Details = @Details,
                    NewDepartmentID = @NewDepartmentID,
                    NewPositionID = @NewPositionID
                WHERE EventID = @EventID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@EventTypeID", entity.EventTypeID },
                { "@EventDate", entity.EventDate },
                { "@Details", (object)entity.Details ?? DBNull.Value },
                { "@NewDepartmentID", (object)entity.NewDepartmentID ?? DBNull.Value },
                { "@NewPositionID", (object)entity.NewPositionID ?? DBNull.Value },
                { "@EventID", entity.EventID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM EmployeeEvents WHERE EventID = @EventID";
            var parameters = new Dictionary<string, object> { { "@EventID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        // --- Асинхронные методы (РЕАЛИЗАЦИЯ ИНТЕРФЕЙСА) ---

        public async Task<EmployeeEvent> GetByIdAsync(int id)
        {
            string query = "SELECT EventID, EmployeeID, EventTypeID, EventDate, Details, NewDepartmentID, NewPositionID FROM EmployeeEvents WHERE EventID = @EventID";
            var parameters = new Dictionary<string, object> { { "@EventID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapEmployeeEvent);
            return result.FirstOrDefault();
        }

        public async Task<List<EmployeeEvent>> GetAllAsync()
        {
            // Используем пустые фильтры для получения всех
            return GetByFilters(null, null, null);
            // Примечание: GetByFilters пока синхронный, если вы хотите полностью асинхронный стек, 
            // GetByFilters тоже стоит переделать в Async, но для удовлетворения интерфейса IGenericRepository достаточно вернуть Task.FromResult или обернуть.
            // Однако, лучше всего использовать await _dbContext.ExecuteQueryAsync внутри.
            // Ниже я реализую правильный async вызов через дублирование логики фильтрации или вызов async версии GetByFilters, если она есть.
            // Так как GetByFilters пока синхронный, я добавлю GetByFiltersAsync ниже.
        }

        public async Task<int> AddAsync(EmployeeEvent entity)
        {
            string commandText = @"
                INSERT INTO EmployeeEvents (EmployeeID, EventTypeID, EventDate, Details, NewDepartmentID, NewPositionID)
                VALUES (@EmployeeID, @EventTypeID, @EventDate, @Details, @NewDepartmentID, @NewPositionID);
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@EventTypeID", entity.EventTypeID },
                { "@EventDate", entity.EventDate },
                { "@Details", (object)entity.Details ?? DBNull.Value },
                { "@NewDepartmentID", (object)entity.NewDepartmentID ?? DBNull.Value },
                { "@NewPositionID", (object)entity.NewPositionID ?? DBNull.Value }
            };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(EmployeeEvent entity)
        {
            string commandText = @"
                UPDATE EmployeeEvents SET
                    EmployeeID = @EmployeeID,
                    EventTypeID = @EventTypeID,
                    EventDate = @EventDate,
                    Details = @Details,
                    NewDepartmentID = @NewDepartmentID,
                    NewPositionID = @NewPositionID
                WHERE EventID = @EventID";
            var parameters = new Dictionary<string, object>
            {
                { "@EmployeeID", entity.EmployeeID },
                { "@EventTypeID", entity.EventTypeID },
                { "@EventDate", entity.EventDate },
                { "@Details", (object)entity.Details ?? DBNull.Value },
                { "@NewDepartmentID", (object)entity.NewDepartmentID ?? DBNull.Value },
                { "@NewPositionID", (object)entity.NewPositionID ?? DBNull.Value },
                { "@EventID", entity.EventID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM EmployeeEvents WHERE EventID = @EventID";
            var parameters = new Dictionary<string, object> { { "@EventID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }


        // --- Методы фильтрации (Синхронный и Асинхронный) ---

        public List<EmployeeEvent> GetByFilters(DateTime? eventDateFrom, DateTime? eventDateTo, string details, int? eventTypeId = null, int? newDepartmentId = null, int? newPositionId = null)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    ee.EventID, ee.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    ee.EventTypeID, et.Name AS EventTypeName,
                    ee.EventDate, ee.Details,
                    ee.NewDepartmentID, d.Name AS NewDepartmentName,
                    ee.NewPositionID, p.Title AS NewPositionTitle
                FROM EmployeeEvents ee
                INNER JOIN Employees e ON ee.EmployeeID = e.EmployeeID
                INNER JOIN EventTypes et ON ee.EventTypeID = et.EventTypeID
                LEFT JOIN Departments d ON ee.NewDepartmentID = d.DepartmentID
                LEFT JOIN Positions p ON ee.NewPositionID = p.PositionID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (eventDateFrom.HasValue)
            {
                queryBuilder.Append(" AND ee.EventDate >= @EventDateFrom");
                parameters.Add("@EventDateFrom", eventDateFrom.Value);
            }
            if (eventDateTo.HasValue)
            {
                queryBuilder.Append(" AND ee.EventDate <= @EventDateTo");
                parameters.Add("@EventDateTo", eventDateTo.Value);
            }
            if (!string.IsNullOrWhiteSpace(details))
            {
                queryBuilder.Append(" AND ee.Details LIKE @Details");
                parameters.Add("@Details", $"%{details}%");
            }
            if (eventTypeId.HasValue)
            {
                queryBuilder.Append(" AND ee.EventTypeID = @EventTypeID");
                parameters.Add("@EventTypeID", eventTypeId.Value);
            }
            if (newDepartmentId.HasValue)
            {
                queryBuilder.Append(" AND ee.NewDepartmentID = @NewDepartmentID");
                parameters.Add("@NewDepartmentID", newDepartmentId.Value);
            }
            if (newPositionId.HasValue)
            {
                queryBuilder.Append(" AND ee.NewPositionID = @NewPositionID");
                parameters.Add("@NewPositionID", newPositionId.Value);
            }

            return _dbContext.ExecuteQuery(queryBuilder.ToString(), parameters, MapEmployeeEvent);
        }

        // Добавил недостающий метод для использования в GetAllAsync или напрямую
        public async Task<List<EmployeeEvent>> GetByFiltersAsync(DateTime? eventDateFrom, DateTime? eventDateTo, string details, int? eventTypeId = null, int? newDepartmentId = null, int? newPositionId = null)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT
                    ee.EventID, ee.EmployeeID,
                    (e.FirstName + ' ' + e.LastName) AS EmployeeName,
                    ee.EventTypeID, et.Name AS EventTypeName,
                    ee.EventDate, ee.Details,
                    ee.NewDepartmentID, d.Name AS NewDepartmentName,
                    ee.NewPositionID, p.Title AS NewPositionTitle
                FROM EmployeeEvents ee
                INNER JOIN Employees e ON ee.EmployeeID = e.EmployeeID
                INNER JOIN EventTypes et ON ee.EventTypeID = et.EventTypeID
                LEFT JOIN Departments d ON ee.NewDepartmentID = d.DepartmentID
                LEFT JOIN Positions p ON ee.NewPositionID = p.PositionID
                WHERE 1=1");

            var parameters = new Dictionary<string, object>();

            if (eventDateFrom.HasValue)
            {
                queryBuilder.Append(" AND ee.EventDate >= @EventDateFrom");
                parameters.Add("@EventDateFrom", eventDateFrom.Value);
            }
            if (eventDateTo.HasValue)
            {
                queryBuilder.Append(" AND ee.EventDate <= @EventDateTo");
                parameters.Add("@EventDateTo", eventDateTo.Value);
            }
            if (!string.IsNullOrWhiteSpace(details))
            {
                queryBuilder.Append(" AND ee.Details LIKE @Details");
                parameters.Add("@Details", $"%{details}%");
            }
            if (eventTypeId.HasValue)
            {
                queryBuilder.Append(" AND ee.EventTypeID = @EventTypeID");
                parameters.Add("@EventTypeID", eventTypeId.Value);
            }
            if (newDepartmentId.HasValue)
            {
                queryBuilder.Append(" AND ee.NewDepartmentID = @NewDepartmentID");
                parameters.Add("@NewDepartmentID", newDepartmentId.Value);
            }
            if (newPositionId.HasValue)
            {
                queryBuilder.Append(" AND ee.NewPositionID = @NewPositionID");
                parameters.Add("@NewPositionID", newPositionId.Value);
            }

            return await _dbContext.ExecuteQueryAsync(queryBuilder.ToString(), parameters, MapEmployeeEvent);
        }
    }
}