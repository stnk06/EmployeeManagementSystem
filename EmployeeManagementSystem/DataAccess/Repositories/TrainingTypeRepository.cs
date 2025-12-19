using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class TrainingTypeRepository : IGenericRepository<TrainingType>
    {
        private readonly DatabaseContext _dbContext;

        public TrainingTypeRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private TrainingType MapTrainingType(SqlDataReader reader)
        {
            return new TrainingType
            {
                TrainingTypeID = reader.GetInt32(reader.GetOrdinal("TrainingTypeID")),
                Name = reader.GetString(reader.GetOrdinal("Name"))
            };
        }

        public TrainingType GetById(int id)
        {
            string query = "SELECT TrainingTypeID, Name FROM TrainingTypes WHERE TrainingTypeID = @TrainingTypeID";
            var parameters = new Dictionary<string, object> { { "@TrainingTypeID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapTrainingType).FirstOrDefault();
        }

        public async Task<TrainingType> GetByIdAsync(int id)
        {
            string query = "SELECT TrainingTypeID, Name FROM TrainingTypes WHERE TrainingTypeID = @TrainingTypeID";
            var parameters = new Dictionary<string, object> { { "@TrainingTypeID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapTrainingType);
            return result.FirstOrDefault();
        }

        public List<TrainingType> GetAll()
        {
            string query = "SELECT TrainingTypeID, Name FROM TrainingTypes";
            return _dbContext.ExecuteQuery(query, null, MapTrainingType);
        }

        public async Task<List<TrainingType>> GetAllAsync()
        {
            string query = "SELECT TrainingTypeID, Name FROM TrainingTypes";
            return await _dbContext.ExecuteQueryAsync(query, null, MapTrainingType);
        }

        public int Add(TrainingType entity)
        {
            string commandText = "INSERT INTO TrainingTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(TrainingType entity)
        {
            string commandText = "INSERT INTO TrainingTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(TrainingType entity)
        {
            string commandText = "UPDATE TrainingTypes SET Name = @Name WHERE TrainingTypeID = @TrainingTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@TrainingTypeID", entity.TrainingTypeID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(TrainingType entity)
        {
            string commandText = "UPDATE TrainingTypes SET Name = @Name WHERE TrainingTypeID = @TrainingTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@TrainingTypeID", entity.TrainingTypeID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM TrainingTypes WHERE TrainingTypeID = @TrainingTypeID";
            var parameters = new Dictionary<string, object> { { "@TrainingTypeID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM TrainingTypes WHERE TrainingTypeID = @TrainingTypeID";
            var parameters = new Dictionary<string, object> { { "@TrainingTypeID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}