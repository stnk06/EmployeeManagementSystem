using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class VacationStatusRepository : IGenericRepository<VacationStatus>
    {
        private readonly DatabaseContext _dbContext;

        public VacationStatusRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private VacationStatus MapVacationStatus(SqlDataReader reader)
        {
            return new VacationStatus
            {
                StatusID = reader.GetInt32(reader.GetOrdinal("StatusID")),
                Name = reader.GetString(reader.GetOrdinal("Name"))
            };
        }

        public VacationStatus GetById(int id)
        {
            string query = "SELECT StatusID, Name FROM VacationStatuses WHERE StatusID = @StatusID";
            var parameters = new Dictionary<string, object> { { "@StatusID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapVacationStatus).FirstOrDefault();
        }

        public async Task<VacationStatus> GetByIdAsync(int id)
        {
            string query = "SELECT StatusID, Name FROM VacationStatuses WHERE StatusID = @StatusID";
            var parameters = new Dictionary<string, object> { { "@StatusID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapVacationStatus);
            return result.FirstOrDefault();
        }

        public List<VacationStatus> GetAll()
        {
            string query = "SELECT StatusID, Name FROM VacationStatuses";
            return _dbContext.ExecuteQuery(query, null, MapVacationStatus);
        }

        public async Task<List<VacationStatus>> GetAllAsync()
        {
            string query = "SELECT StatusID, Name FROM VacationStatuses";
            return await _dbContext.ExecuteQueryAsync(query, null, MapVacationStatus);
        }

        public int Add(VacationStatus entity)
        {
            string commandText = "INSERT INTO VacationStatuses (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(VacationStatus entity)
        {
            string commandText = "INSERT INTO VacationStatuses (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(VacationStatus entity)
        {
            string commandText = "UPDATE VacationStatuses SET Name = @Name WHERE StatusID = @StatusID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@StatusID", entity.StatusID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(VacationStatus entity)
        {
            string commandText = "UPDATE VacationStatuses SET Name = @Name WHERE StatusID = @StatusID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@StatusID", entity.StatusID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM VacationStatuses WHERE StatusID = @StatusID";
            var parameters = new Dictionary<string, object> { { "@StatusID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM VacationStatuses WHERE StatusID = @StatusID";
            var parameters = new Dictionary<string, object> { { "@StatusID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}