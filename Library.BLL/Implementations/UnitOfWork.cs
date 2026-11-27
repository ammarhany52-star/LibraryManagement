using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;

namespace Library.BLL.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(ApplicationDbContext dbContext)
            => _dbContext = dbContext;

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            if (!_repositories.TryGetValue(typeof(TEntity), out var repository))
            {
                repository = new GenericRepository<TEntity>(_dbContext);
                _repositories[typeof(TEntity)] = repository;
            }
            return (IGenericRepository<TEntity>)repository;
        }

        public async Task<int> SaveChangesAsync()
            => await _dbContext.SaveChangesAsync();
    }
}
