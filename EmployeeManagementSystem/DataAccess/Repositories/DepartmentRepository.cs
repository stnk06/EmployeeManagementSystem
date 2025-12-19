using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class DepartmentRepository : IGenericRepository<Department>
    {
        private readonly DatabaseContext _dbContext;

        public DepartmentRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private Department MapDepartment(SqlDataReader reader)
        {
            var department = new Department
            {
                DepartmentID = reader.GetInt32(reader.GetOrdinal("DepartmentID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                HeadEmployeeID = reader.IsDBNull(reader.GetOrdinal("HeadEmployeeID")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("HeadEmployeeID"))
            };

            try
            {
                if (!reader.IsDBNull(reader.GetOrdinal("HeadName")))
                {
                    department.HeadName = reader.GetString(reader.GetOrdinal("HeadName"));
                }
            }
            catch (IndexOutOfRangeException) { }

            return department;
        }

        private const string BaseSelectQuery = @"
            SELECT 
                d.DepartmentID, 
                d.Name, 
                d.HeadEmployeeID,
                (e.FirstName + ' ' + e.LastName) AS HeadName
            FROM Departments d
            LEFT JOIN Employees e ON d.HeadEmployeeID = e.EmployeeID";

        public Department GetById(int id)
        {
            string query = $"{BaseSelectQuery} WHERE d.DepartmentID = @DepartmentID";
            var parameters = new Dictionary<string, object> { { "@DepartmentID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapDepartment).FirstOrDefault();
        }

        public async Task<Department> GetByIdAsync(int id)
        {
            string query = $"{BaseSelectQuery} WHERE d.DepartmentID = @DepartmentID";
            var parameters = new Dictionary<string, object> { { "@DepartmentID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapDepartment);
            return result.FirstOrDefault();
        }

        public List<Department> GetAll()
        {
            return _dbContext.ExecuteQuery(BaseSelectQuery, null, MapDepartment);
        }

        public async Task<List<Department>> GetAllAsync()
        {
            return await _dbContext.ExecuteQueryAsync(BaseSelectQuery, null, MapDepartment);
        }

        public int Add(Department entity)
        {
            string commandText = @"
                INSERT INTO Departments (Name, HeadEmployeeID) 
                VALUES (@Name, @HeadEmployeeID); 
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@HeadEmployeeID", (object)entity.HeadEmployeeID ?? DBNull.Value }
            };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(Department entity)
        {
            string commandText = @"
                INSERT INTO Departments (Name, HeadEmployeeID) 
                VALUES (@Name, @HeadEmployeeID); 
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@HeadEmployeeID", (object)entity.HeadEmployeeID ?? DBNull.Value }
            };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(Department entity)
        {
            string commandText = @"
                UPDATE Departments 
                SET Name = @Name, HeadEmployeeID = @HeadEmployeeID 
                WHERE DepartmentID = @DepartmentID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@HeadEmployeeID", (object)entity.HeadEmployeeID ?? DBNull.Value },
                { "@DepartmentID", entity.DepartmentID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(Department entity)
        {
            string commandText = @"
                UPDATE Departments 
                SET Name = @Name, HeadEmployeeID = @HeadEmployeeID 
                WHERE DepartmentID = @DepartmentID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@HeadEmployeeID", (object)entity.HeadEmployeeID ?? DBNull.Value },
                { "@DepartmentID", entity.DepartmentID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM Departments WHERE DepartmentID = @DepartmentID";
            var parameters = new Dictionary<string, object> { { "@DepartmentID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM Departments WHERE DepartmentID = @DepartmentID";
            var parameters = new Dictionary<string, object> { { "@DepartmentID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}