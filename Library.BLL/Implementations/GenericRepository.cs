using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Implementations
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(ApplicationDbContext dbContext)
            => _dbSet = dbContext.Set<TEntity>();

        public IQueryable<TEntity> Query() => _dbSet.AsQueryable();

        public async Task<TEntity?> GetAsync(int id)
            => await _dbSet.FirstOrDefaultAsync(e => e.Id == id); // respects the soft-delete filter

        public async Task CreateAsync(TEntity entity)
            => await _dbSet.AddAsync(entity);

        // Soft delete: the entity must be tracked (loaded through this repository)
        public void Delete(TEntity entity)
            => entity.IsDeleted = true;
    }
}
