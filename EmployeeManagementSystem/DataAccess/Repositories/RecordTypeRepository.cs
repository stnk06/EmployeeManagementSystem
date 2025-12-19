using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class RecordTypeRepository : IGenericRepository<RecordType>
    {
        private readonly DatabaseContext _dbContext;

        public RecordTypeRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private RecordType MapRecordType(SqlDataReader reader)
        {
            return new RecordType
            {
                RecordTypeID = reader.GetInt32(reader.GetOrdinal("RecordTypeID")),
                Name = reader.GetString(reader.GetOrdinal("Name"))
            };
        }

        public RecordType GetById(int id)
        {
            string query = "SELECT RecordTypeID, Name FROM RecordTypes WHERE RecordTypeID = @RecordTypeID";
            var parameters = new Dictionary<string, object> { { "@RecordTypeID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapRecordType).FirstOrDefault();
        }

        public async Task<RecordType> GetByIdAsync(int id)
        {
            string query = "SELECT RecordTypeID, Name FROM RecordTypes WHERE RecordTypeID = @RecordTypeID";
            var parameters = new Dictionary<string, object> { { "@RecordTypeID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapRecordType);
            return result.FirstOrDefault();
        }

        public List<RecordType> GetAll()
        {
            string query = "SELECT RecordTypeID, Name FROM RecordTypes";
            return _dbContext.ExecuteQuery(query, null, MapRecordType);
        }

        public async Task<List<RecordType>> GetAllAsync()
        {
            string query = "SELECT RecordTypeID, Name FROM RecordTypes";
            return await _dbContext.ExecuteQueryAsync(query, null, MapRecordType);
        }

        public int Add(RecordType entity)
        {
            string commandText = "INSERT INTO RecordTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(RecordType entity)
        {
            string commandText = "INSERT INTO RecordTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(RecordType entity)
        {
            string commandText = "UPDATE RecordTypes SET Name = @Name WHERE RecordTypeID = @RecordTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@RecordTypeID", entity.RecordTypeID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(RecordType entity)
        {
            string commandText = "UPDATE RecordTypes SET Name = @Name WHERE RecordTypeID = @RecordTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@RecordTypeID", entity.RecordTypeID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM RecordTypes WHERE RecordTypeID = @RecordTypeID";
            var parameters = new Dictionary<string, object> { { "@RecordTypeID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM RecordTypes WHERE RecordTypeID = @RecordTypeID";
            var parameters = new Dictionary<string, object> { { "@RecordTypeID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}