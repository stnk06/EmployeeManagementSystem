using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class PositionRepository : IGenericRepository<Position>
    {
        private readonly DatabaseContext _dbContext;

        public PositionRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private Position MapPosition(SqlDataReader reader)
        {
            return new Position
            {
                PositionID = reader.GetInt32(reader.GetOrdinal("PositionID")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                BaseSalary = reader.GetDecimal(reader.GetOrdinal("BaseSalary"))
            };
        }

        public Position GetById(int id)
        {
            string query = "SELECT PositionID, Title, BaseSalary FROM Positions WHERE PositionID = @PositionID";
            var parameters = new Dictionary<string, object> { { "@PositionID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapPosition).FirstOrDefault();
        }

        public async Task<Position> GetByIdAsync(int id)
        {
            string query = "SELECT PositionID, Title, BaseSalary FROM Positions WHERE PositionID = @PositionID";
            var parameters = new Dictionary<string, object> { { "@PositionID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapPosition);
            return result.FirstOrDefault();
        }

        public List<Position> GetAll()
        {
            string query = "SELECT PositionID, Title, BaseSalary FROM Positions";
            return _dbContext.ExecuteQuery(query, null, MapPosition);
        }

        public async Task<List<Position>> GetAllAsync()
        {
            string query = "SELECT PositionID, Title, BaseSalary FROM Positions";
            return await _dbContext.ExecuteQueryAsync(query, null, MapPosition);
        }

        public int Add(Position entity)
        {
            string commandText = "INSERT INTO Positions (Title, BaseSalary) VALUES (@Title, @BaseSalary); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@Title", entity.Title },
                { "@BaseSalary", entity.BaseSalary }
            };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(Position entity)
        {
            string commandText = "INSERT INTO Positions (Title, BaseSalary) VALUES (@Title, @BaseSalary); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object>
            {
                { "@Title", entity.Title },
                { "@BaseSalary", entity.BaseSalary }
            };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(Position entity)
        {
            string commandText = "UPDATE Positions SET Title = @Title, BaseSalary = @BaseSalary WHERE PositionID = @PositionID";
            var parameters = new Dictionary<string, object>
            {
                { "@Title", entity.Title },
                { "@BaseSalary", entity.BaseSalary },
                { "@PositionID", entity.PositionID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(Position entity)
        {
            string commandText = "UPDATE Positions SET Title = @Title, BaseSalary = @BaseSalary WHERE PositionID = @PositionID";
            var parameters = new Dictionary<string, object>
            {
                { "@Title", entity.Title },
                { "@BaseSalary", entity.BaseSalary },
                { "@PositionID", entity.PositionID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM Positions WHERE PositionID = @PositionID";
            var parameters = new Dictionary<string, object> { { "@PositionID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM Positions WHERE PositionID = @PositionID";
            var parameters = new Dictionary<string, object> { { "@PositionID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}