using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EmployeeManagementSystem.DataAccess.Entities;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class EmployeeRepository : IGenericRepository<Employee>
    {
        private readonly DatabaseContext _dbContext;

        public EmployeeRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private Employee MapEmployee(SqlDataReader reader)
        {
            var employee = new Employee
            {
                EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                BirthDate = reader.GetDateTime(reader.GetOrdinal("BirthDate")),
                HireDate = reader.GetDateTime(reader.GetOrdinal("HireDate")),
                DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")),
                PositionID = reader.GetInt32(reader.GetOrdinal("PositionID")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                VacationDaysBalance = reader.IsDBNull(reader.GetOrdinal("VacationDaysBalance")) ? 28 : reader.GetInt32(reader.GetOrdinal("VacationDaysBalance"))
            };

            // Проверяем наличие колонки IsArchived, чтобы не ломать код, если БД еще не обновлена
            try
            {
                int archiveOrdinal = reader.GetOrdinal("IsArchived");
                if (!reader.IsDBNull(archiveOrdinal))
                    employee.IsArchived = reader.GetBoolean(archiveOrdinal);
            }
            catch { /* Игнорируем, если колонки нет (для совместимости) */ }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("DepartmentName")))
                    employee.DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName"));
            }
            catch (IndexOutOfRangeException) { }

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("PositionTitle")))
                    employee.PositionTitle = reader.GetString(reader.GetOrdinal("PositionTitle"));
            }
            catch (IndexOutOfRangeException) { }

            return employee;
        }

        public Employee GetById(int id)
        {
            string query = "SELECT * FROM Employees WHERE EmployeeID = @EmployeeID";
            var parameters = new Dictionary<string, object> { { "@EmployeeID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapEmployee).FirstOrDefault();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            string query = "SELECT * FROM Employees WHERE EmployeeID = @EmployeeID";
            var parameters = new Dictionary<string, object> { { "@EmployeeID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapEmployee);
            return result.FirstOrDefault();
        }

        public async Task<Employee> GetFullEmployeeDataAsync(int id)
        {
            string query = @"
                SELECT 
                    e.*,
                    d.Name AS DepartmentName,
                    p.Title AS PositionTitle
                FROM Employees e
                INNER JOIN Departments d ON e.DepartmentID = d.DepartmentID
                INNER JOIN Positions p ON e.PositionID = p.PositionID
                WHERE e.EmployeeID = @EmployeeID";
            var parameters = new Dictionary<string, object> { { "@EmployeeID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapEmployee);
            return result.FirstOrDefault();
        }

        // --- ОСНОВНЫЕ МЕТОДЫ (Только активные сотрудники) ---

        public List<Employee> GetByFilters(string firstName, string lastName, DateTime? hireDateFrom, DateTime? hireDateTo, int? departmentId = null, int? positionId = null)
        {
            // Фильтруем IsArchived = 0 (или NULL для совместимости)
            var queryBuilder = new StringBuilder(@"
                SELECT 
                    e.*,
                    d.Name AS DepartmentName,
                    p.Title AS PositionTitle
                FROM Employees e
                INNER JOIN Departments d ON e.DepartmentID = d.DepartmentID
                INNER JOIN Positions p ON e.PositionID = p.PositionID
                WHERE (e.IsArchived = 0 OR e.IsArchived IS NULL)");

            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                queryBuilder.Append(" AND e.FirstName LIKE @FirstName");
                parameters.Add("@FirstName", $"%{firstName}%");
            }
            if (!string.IsNullOrWhiteSpace(lastName))
            {
                queryBuilder.Append(" AND e.LastName LIKE @LastName");
                parameters.Add("@LastName", $"%{lastName}%");
            }
            if (hireDateFrom.HasValue)
            {
                queryBuilder.Append(" AND e.HireDate >= @HireDateFrom");
                parameters.Add("@HireDateFrom", hireDateFrom.Value);
            }
            if (hireDateTo.HasValue)
            {
                queryBuilder.Append(" AND e.HireDate <= @HireDateTo");
                parameters.Add("@HireDateTo", hireDateTo.Value);
            }
            if (departmentId.HasValue)
            {
                queryBuilder.Append(" AND e.DepartmentID = @DepartmentID");
                parameters.Add("@DepartmentID", departmentId.Value);
            }
            if (positionId.HasValue)
            {
                queryBuilder.Append(" AND e.PositionID = @PositionID");
                parameters.Add("@PositionID", positionId.Value);
            }

            return _dbContext.ExecuteQuery(queryBuilder.ToString(), parameters, MapEmployee);
        }

        public async Task<List<Employee>> GetByFiltersAsync(string firstName, string lastName, DateTime? hireDateFrom, DateTime? hireDateTo, int? departmentId = null, int? positionId = null)
        {
            var queryBuilder = new StringBuilder(@"
                SELECT 
                    e.*,
                    d.Name AS DepartmentName,
                    p.Title AS PositionTitle
                FROM Employees e
                INNER JOIN Departments d ON e.DepartmentID = d.DepartmentID
                INNER JOIN Positions p ON e.PositionID = p.PositionID
                WHERE (e.IsArchived = 0 OR e.IsArchived IS NULL)");

            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                queryBuilder.Append(" AND e.FirstName LIKE @FirstName");
                parameters.Add("@FirstName", $"%{firstName}%");
            }
            if (!string.IsNullOrWhiteSpace(lastName))
            {
                queryBuilder.Append(" AND e.LastName LIKE @LastName");
                parameters.Add("@LastName", $"%{lastName}%");
            }
            if (hireDateFrom.HasValue)
            {
                queryBuilder.Append(" AND e.HireDate >= @HireDateFrom");
                parameters.Add("@HireDateFrom", hireDateFrom.Value);
            }
            if (hireDateTo.HasValue)
            {
                queryBuilder.Append(" AND e.HireDate <= @HireDateTo");
                parameters.Add("@HireDateTo", hireDateTo.Value);
            }
            if (departmentId.HasValue)
            {
                queryBuilder.Append(" AND e.DepartmentID = @DepartmentID");
                parameters.Add("@DepartmentID", departmentId.Value);
            }
            if (positionId.HasValue)
            {
                queryBuilder.Append(" AND e.PositionID = @PositionID");
                parameters.Add("@PositionID", positionId.Value);
            }

            return await _dbContext.ExecuteQueryAsync(queryBuilder.ToString(), parameters, MapEmployee);
        }

        public List<Employee> GetAll()
        {
            return GetByFilters(null, null, null, null);
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await GetByFiltersAsync(null, null, null, null);
        }


        public async Task<List<Employee>> GetArchivedAsync()
        {
            string query = @"
                SELECT 
                    e.*,
                    d.Name AS DepartmentName,
                    p.Title AS PositionTitle
                FROM Employees e
                INNER JOIN Departments d ON e.DepartmentID = d.DepartmentID
                INNER JOIN Positions p ON e.PositionID = p.PositionID
                WHERE e.IsArchived = 1";

            return await _dbContext.ExecuteQueryAsync(query, null, MapEmployee);
        }

        public async Task<bool> RestoreAsync(int id)
        {
            string commandText = "UPDATE Employees SET IsArchived = 0 WHERE EmployeeID = @EmployeeID";
            var parameters = new Dictionary<string, object> { { "@EmployeeID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }


        public bool Delete(int id)
        {
            string commandText = @"
                BEGIN TRANSACTION;
                UPDATE Departments SET HeadEmployeeID = NULL WHERE HeadEmployeeID = @EmployeeID;
                UPDATE Employees SET IsArchived = 1 WHERE EmployeeID = @EmployeeID;
                COMMIT TRANSACTION;";

            var parameters = new Dictionary<string, object> { { "@EmployeeID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = @"
                BEGIN TRANSACTION;
                UPDATE Departments SET HeadEmployeeID = NULL WHERE HeadEmployeeID = @EmployeeID;
                UPDATE Employees SET IsArchived = 1 WHERE EmployeeID = @EmployeeID;
                COMMIT TRANSACTION;";

            var parameters = new Dictionary<string, object> { { "@EmployeeID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }


        public int Add(Employee entity)
        {
            string commandText = @"
                INSERT INTO Employees (FirstName, LastName, BirthDate, HireDate, DepartmentID, PositionID, Email, Phone, VacationDaysBalance, IsArchived)
                VALUES (@FirstName, @LastName, @BirthDate, @HireDate, @DepartmentID, @PositionID, @Email, @Phone, @VacationDaysBalance, 0);
                SELECT SCOPE_IDENTITY();";

            var parameters = CreateParameters(entity);
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(Employee entity)
        {
            string commandText = @"
                INSERT INTO Employees (FirstName, LastName, BirthDate, HireDate, DepartmentID, PositionID, Email, Phone, VacationDaysBalance, IsArchived)
                VALUES (@FirstName, @LastName, @BirthDate, @HireDate, @DepartmentID, @PositionID, @Email, @Phone, @VacationDaysBalance, 0);
                SELECT SCOPE_IDENTITY();";

            var parameters = CreateParameters(entity);
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(Employee entity)
        {
            string commandText = @"
                UPDATE Employees SET
                    FirstName = @FirstName, LastName = @LastName,
                    BirthDate = @BirthDate, HireDate = @HireDate,
                    DepartmentID = @DepartmentID, PositionID = @PositionID,
                    Email = @Email, Phone = @Phone,
                    VacationDaysBalance = @VacationDaysBalance
                WHERE EmployeeID = @EmployeeID";

            var parameters = CreateParameters(entity);
            parameters.Add("@EmployeeID", entity.EmployeeID);
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(Employee entity)
        {
            string commandText = @"
                UPDATE Employees SET
                    FirstName = @FirstName, LastName = @LastName,
                    BirthDate = @BirthDate, HireDate = @HireDate,
                    DepartmentID = @DepartmentID, PositionID = @PositionID,
                    Email = @Email, Phone = @Phone,
                    VacationDaysBalance = @VacationDaysBalance
                WHERE EmployeeID = @EmployeeID";

            var parameters = CreateParameters(entity);
            parameters.Add("@EmployeeID", entity.EmployeeID);
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        private Dictionary<string, object> CreateParameters(Employee entity)
        {
            return new Dictionary<string, object>
            {
                { "@FirstName", entity.FirstName },
                { "@LastName", entity.LastName },
                { "@BirthDate", entity.BirthDate },
                { "@HireDate", entity.HireDate },
                { "@DepartmentID", entity.DepartmentID },
                { "@PositionID", entity.PositionID },
                { "@Email", (object)entity.Email ?? DBNull.Value },
                { "@Phone", (object)entity.Phone ?? DBNull.Value },
                { "@VacationDaysBalance", entity.VacationDaysBalance }
            };
        }
    }
}