using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;

namespace Jahesh.SmartWallet.Persistence.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : AggregateRoot
{
    public readonly SmartWalletDbContext DbContext;
    protected DbSet<TEntity> Entities { get; }
    protected IQueryable<TEntity> Table => Entities;
    protected IQueryable<TEntity> TableNoTracking => Entities.AsNoTracking();

    public Repository(SmartWalletDbContext dbContext)
    {
        DbContext = dbContext;
        Entities = DbContext.Set<TEntity>();
    }

    public Task<List<TEntity>> ListAllAsync(CancellationToken cancellationToken)
    {
        return Entities.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await Entities.AddAsync(entity, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        Entities.Update(entity);
    }

    public Task DeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        Entities.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<TEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await Entities.FindAsync([id], cancellationToken: cancellationToken);
        return result;
    }
}