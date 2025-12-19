using System.Collections.Generic;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.DataAccess.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        #region Synchronous Methods (Оставлены для обратной совместимости)

        T GetById(int id);
        List<T> GetAll();
        int Add(T entity);
        bool Update(T entity);
        bool Delete(int id);

        #endregion

        #region Asynchronous Methods (Новые методы)
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<int> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        #endregion
    }
}