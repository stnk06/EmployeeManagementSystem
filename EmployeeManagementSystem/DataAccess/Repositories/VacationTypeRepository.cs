using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using EmployeeManagementSystem.DataAccess.Entities;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public class VacationTypeRepository : IGenericRepository<VacationType>
    {
        private readonly DatabaseContext _dbContext;

        public VacationTypeRepository()
        {
            _dbContext = new DatabaseContext();
        }

        private VacationType MapVacationType(SqlDataReader reader)
        {
            return new VacationType
            {
                VacationTypeID = reader.GetInt32(reader.GetOrdinal("VacationTypeID")),
                Name = reader.GetString(reader.GetOrdinal("Name"))
            };
        }

        public VacationType GetById(int id)
        {
            string query = "SELECT VacationTypeID, Name FROM VacationTypes WHERE VacationTypeID = @VacationTypeID";
            var parameters = new Dictionary<string, object> { { "@VacationTypeID", id } };
            return _dbContext.ExecuteQuery(query, parameters, MapVacationType).FirstOrDefault();
        }

        public async Task<VacationType> GetByIdAsync(int id)
        {
            string query = "SELECT VacationTypeID, Name FROM VacationTypes WHERE VacationTypeID = @VacationTypeID";
            var parameters = new Dictionary<string, object> { { "@VacationTypeID", id } };
            var result = await _dbContext.ExecuteQueryAsync(query, parameters, MapVacationType);
            return result.FirstOrDefault();
        }

        public List<VacationType> GetAll()
        {
            string query = "SELECT VacationTypeID, Name FROM VacationTypes";
            return _dbContext.ExecuteQuery(query, null, MapVacationType);
        }

        public async Task<List<VacationType>> GetAllAsync()
        {
            string query = "SELECT VacationTypeID, Name FROM VacationTypes";
            return await _dbContext.ExecuteQueryAsync(query, null, MapVacationType);
        }

        public int Add(VacationType entity)
        {
            string commandText = "INSERT INTO VacationTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            return Convert.ToInt32(_dbContext.ExecuteScalar(commandText, parameters));
        }

        public async Task<int> AddAsync(VacationType entity)
        {
            string commandText = "INSERT INTO VacationTypes (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";
            var parameters = new Dictionary<string, object> { { "@Name", entity.Name } };
            object result = await _dbContext.ExecuteScalarAsync(commandText, parameters);
            return Convert.ToInt32(result);
        }

        public bool Update(VacationType entity)
        {
            string commandText = "UPDATE VacationTypes SET Name = @Name WHERE VacationTypeID = @VacationTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@VacationTypeID", entity.VacationTypeID }
            };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> UpdateAsync(VacationType entity)
        {
            string commandText = "UPDATE VacationTypes SET Name = @Name WHERE VacationTypeID = @VacationTypeID";
            var parameters = new Dictionary<string, object>
            {
                { "@Name", entity.Name },
                { "@VacationTypeID", entity.VacationTypeID }
            };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string commandText = "DELETE FROM VacationTypes WHERE VacationTypeID = @VacationTypeID";
            var parameters = new Dictionary<string, object> { { "@VacationTypeID", id } };
            return _dbContext.ExecuteNonQuery(commandText, parameters) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string commandText = "DELETE FROM VacationTypes WHERE VacationTypeID = @VacationTypeID";
            var parameters = new Dictionary<string, object> { { "@VacationTypeID", id } };
            return await _dbContext.ExecuteNonQueryAsync(commandText, parameters) > 0;
        }
    }
}