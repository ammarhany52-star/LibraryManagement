using Library.DAL.Models;

namespace Library.BLL.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity; // _unitOfWork.Repository<Book>()
        Task<int> SaveChangesAsync();
    }
}
