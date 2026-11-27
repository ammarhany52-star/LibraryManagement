using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    /// <summary>
    /// Shared CRUD logic. Each entity service only overrides the parts that differ
    /// (includes, search, validation, which fields can be updated).
    /// </summary>
    public abstract class CrudService<T> : ICrudService<T> where T : BaseEntity
    {
        protected readonly IUnitOfWork UnitOfWork;

        protected CrudService(IUnitOfWork unitOfWork)
            => UnitOfWork = unitOfWork;

        protected abstract string EntityName { get; }

        // ---- Hooks ----
        protected virtual IQueryable<T> Query() => UnitOfWork.Repository<T>().Query();
        protected virtual IQueryable<T> ApplySearch(IQueryable<T> query, string search) => query;
        protected virtual IQueryable<T> ApplyOrder(IQueryable<T> query) => query.OrderBy(e => e.Id);
        protected virtual Task<string?> ValidateAsync(T entity) => Task.FromResult<string?>(null);
        protected virtual Task<string?> ValidateDeleteAsync(T entity) => Task.FromResult<string?>(null);
        protected virtual void OnCreating(T entity) { }
        /// <summary>Copies the editable fields. Returns an error message, or null on success.</summary>
        protected abstract string? ApplyUpdate(T existing, T incoming);

        // ---- Operations ----
        public async Task<Result<PaginatedList<T>>> GetAllAsync(int pageIndex, int pageSize, string? search = null)
        {
            var query = Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
                query = ApplySearch(query, search.Trim());

            var page = await PaginatedList<T>.CreateAsync(ApplyOrder(query), pageIndex, pageSize);
            return Result<PaginatedList<T>>.Success(page);
        }

        public async Task<Result<List<T>>> GetAllListAsync()
            => Result<List<T>>.Success(await ApplyOrder(Query().AsNoTracking()).ToListAsync());

        public async Task<Result<T>> GetByIdAsync(int id)
        {
            var entity = await Query().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            return entity is null
                ? Result<T>.Failure($"{EntityName} is not found.")
                : Result<T>.Success(entity);
        }

        public async Task<Result<T>> CreateAsync(T entity)
        {
            // Protect against over-posting of base fields
            entity.Id = 0;
            entity.IsDeleted = false;

            var error = await ValidateAsync(entity);
            if (error is not null)
                return Result<T>.Failure(error);

            OnCreating(entity);
            await UnitOfWork.Repository<T>().CreateAsync(entity);
            await UnitOfWork.SaveChangesAsync();
            return Result<T>.Success(entity);
        }

        public async Task<Result<T>> UpdateAsync(T entity)
        {
            var existing = await Query().FirstOrDefaultAsync(e => e.Id == entity.Id); // tracked
            if (existing is null)
                return Result<T>.Failure($"{EntityName} is not found.");

            var error = await ValidateAsync(entity) ?? ApplyUpdate(existing, entity);
            if (error is not null)
                return Result<T>.Failure(error);

            await UnitOfWork.SaveChangesAsync();
            return Result<T>.Success(existing);
        }

        public async Task<Result<T>> DeleteAsync(int id)
        {
            var entity = await Query().FirstOrDefaultAsync(e => e.Id == id); // tracked
            if (entity is null)
                return Result<T>.Failure($"{EntityName} is not found.");

            var error = await ValidateDeleteAsync(entity);
            if (error is not null)
                return Result<T>.Failure(error);

            UnitOfWork.Repository<T>().Delete(entity);
            await UnitOfWork.SaveChangesAsync();
            return Result<T>.Success(entity);
        }
    }
}
