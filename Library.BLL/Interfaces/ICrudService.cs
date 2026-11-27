using Library.BLL.Models;
using Library.DAL.Models;

namespace Library.BLL.Interfaces
{
    public interface ICrudService<T> where T : BaseEntity
    {
        Task<Result<PaginatedList<T>>> GetAllAsync(int pageIndex, int pageSize, string? search = null);
        Task<Result<List<T>>> GetAllListAsync(); // for dropdowns
        Task<Result<T>> GetByIdAsync(int id);
        Task<Result<T>> CreateAsync(T entity);
        Task<Result<T>> UpdateAsync(T entity);
        Task<Result<T>> DeleteAsync(int id);
    }
}
