using Library.DAL.Models;

namespace Library.BLL.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        IQueryable<TEntity> Query();
        Task<TEntity?> GetAsync(int id);
        Task CreateAsync(TEntity entity);
        void Delete(TEntity entity); // soft delete
    }
}
