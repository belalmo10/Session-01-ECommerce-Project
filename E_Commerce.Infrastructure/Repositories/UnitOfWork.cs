using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _context;
        private readonly Dictionary<string , object> _repositories = [];

        public UnitOfWork(StoreDbContext context)
        {
            _context = context;
        }
        public IGenericRepositories<TEntity , Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var typeName = typeof(TEntity).Name;

            if ( _repositories.TryGetValue(typeName , out var repository) )
                return (IGenericRepositories<TEntity , Tkey>) repository;

            var repo = new GenericRepositories<TEntity , Tkey>(_context);

            _repositories[typeName] = repo;
            return repo;
        }

        public async Task<int> SaveChangeAsync(CancellationToken ct)
        {
            return await _context.SaveChangesAsync(ct);
        }
    }
}
