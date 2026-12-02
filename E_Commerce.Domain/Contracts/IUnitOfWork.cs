using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Contracts
{
    public interface IUnitOfWork
    {
        IGenericRepositories<TEntity , Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>;

        Task<int> SaveChangeAsync(CancellationToken ct = default);
    }
}
