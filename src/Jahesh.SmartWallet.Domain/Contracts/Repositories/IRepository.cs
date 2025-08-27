using Jahesh.SmartWallet.Domain.Common;

namespace Jahesh.SmartWallet.Domain.Contracts.Repositories;

public interface IRepository<TEntity>
where TEntity : AggregateRoot
{
    Task<List<TEntity>> ListAllAsync(CancellationToken cancellationToken);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken);

    void Update(TEntity entity);

    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken);

    Task<TEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
}