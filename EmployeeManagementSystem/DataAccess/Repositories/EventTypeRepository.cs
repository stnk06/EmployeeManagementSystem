using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class EventTypeRepository : IGenericRepository<EventType>
    {
        private readonly DatabaseContext _dbContext;

        public EventTypeRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private EventType MapEventType(SqlDataReader reader)
        {
            return new EventType
            {
                EventTypeID = reader.GetInt32(reader.GetOrdinal("EventTypeID")),
                Name = reader.GetString(reader.GetOrdinal("Name"))
            };
        }

        public EventType GetById(int id)
        {
            string query = "SELECT EventTypeID, Name FROM EventTypes WHERE EventTypeID = @EventTypeID";
            var parameters = new Dictionary<string, object> { { "@EventTypeID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapEventType).FirstOrDefault();
        }

        public async Task<EventType> GetByIdAsync(int id)
        {
            string query = "SELECT EventTypeID, Name FROM EventTypes WHERE EventTypeID = @EventTypeID";
            var parameters = new Dictionary<string, object> { { "@EventTypeID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapEventType);
            return result.FirstOrDefault();
        }

        public List<EventType> GetAll()
        {
            string query = "SELECT EventTypeID, Name FROM EventTypes";
            return _dbContext.ExecuteQuery(query, null, MapEventType);
        }

        public async Task<List<EventType>> GetAllAsync()
        {
            string query = "SELECT EventTypeID, Name FROM EventTypes";
            return await _dbContext.ExecuteQueryAsync(query, null, MapEventType);
        }

        public int Add(EventType entity)
        {
            string commandText = "INSERT INTO EventTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(EventType entity)
        {
            string commandText = "INSERT INTO EventTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(EventType entity)
        {
            string commandText = "UPDATE EventTypes SET Name = @Name WHERE EventTypeID = @EventTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@EventTypeID", entity.EventTypeID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(EventType entity)
        {
            string commandText = "UPDATE EventTypes SET Name = @Name WHERE EventTypeID = @EventTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@EventTypeID", entity.EventTypeID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM EventTypes WHERE EventTypeID = @EventTypeID";
            var parameters = new Dictionary<string, object> { { "@EventTypeID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM EventTypes WHERE EventTypeID = @EventTypeID";
            var parameters = new Dictionary<string, object> { { "@EventTypeID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}