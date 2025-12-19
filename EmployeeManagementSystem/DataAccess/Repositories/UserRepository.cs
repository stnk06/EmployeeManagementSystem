using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class UserRepository : IGenericRepository<User>
    {
        private readonly DatabaseContext _dbContext;

        public UserRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private User MapUser(SqlDataReader reader)
        {
            return new User
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                FullName = reader.IsDBNull(reader.GetOrdinal("FullName")) ? null : reader.GetString(reader.GetOrdinal("FullName"))
            };
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            string query = "SELECT UserID, Username, PasswordHash, Role, FullName FROM Users WHERE Username = @Username";
            var parameters = new Dictionary<string, object> { { "@Username", username } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapUser);
            return result.FirstOrDefault();
        }

        public User GetById(int id)
        {
            string query = "SELECT UserID, Username, PasswordHash, Role, FullName FROM Users WHERE UserID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapUser).FirstOrDefault();
        }

        public async Task<User> GetByIdAsync(int id)
        {
            string query = "SELECT UserID, Username, PasswordHash, Role, FullName FROM Users WHERE UserID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapUser);
            return result.FirstOrDefault();
        }

        public List<User> GetAll()
        {
            string query = "SELECT UserID, Username, PasswordHash, Role, FullName FROM Users";
            return _dbContext.ExecuteQuery(query, null, MapUser);
        }

        public async Task<List<User>> GetAllAsync()
        {
            string query = "SELECT UserID, Username, PasswordHash, Role, FullName FROM Users";
            return await _dbContext.ExecuteQueryAsync(query, null, MapUser);
        }

        public int Add(User entity)
        {
            string commandText = @"
                INSERT INTO Users (Username, PasswordHash, Role, FullName) 
                VALUES (@Username, @PasswordHash, @Role, @FullName); 
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", entity.Username },
                { "@PasswordHash", entity.PasswordHash },
                { "@Role", entity.Role },
                { "@FullName", (object)entity.FullName ?? DBNull.Value }
            };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(User entity)
        {
            string commandText = @"
                INSERT INTO Users (Username, PasswordHash, Role, FullName) 
                VALUES (@Username, @PasswordHash, @Role, @FullName); 
                SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", entity.Username },
                { "@PasswordHash", entity.PasswordHash },
                { "@Role", entity.Role },
                { "@FullName", (object)entity.FullName ?? DBNull.Value }
            };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(User entity)
        {
            string commandText = @"
                UPDATE Users SET 
                    Username = @Username, 
                    PasswordHash = @PasswordHash, 
                    Role = @Role, 
                    FullName = @FullName 
                WHERE UserID = @UserID";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", entity.Username },
                { "@PasswordHash", entity.PasswordHash },
                { "@Role", entity.Role },
                { "@FullName", (object)entity.FullName ?? DBNull.Value },
                { "@UserID", entity.UserID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(User entity)
        {
            string commandText = @"
                UPDATE Users SET 
                    Username = @Username, 
                    PasswordHash = @PasswordHash, 
                    Role = @Role, 
                    FullName = @FullName 
                WHERE UserID = @UserID";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", entity.Username },
                { "@PasswordHash", entity.PasswordHash },
                { "@Role", entity.Role },
                { "@FullName", (object)entity.FullName ?? DBNull.Value },
                { "@UserID", entity.UserID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM Users WHERE UserID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM Users WHERE UserID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}