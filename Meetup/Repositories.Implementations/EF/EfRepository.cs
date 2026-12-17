using Microsoft.EntityFrameworkCore;
using Meetup.Domain.Base;
using Meetup.Domain.Repositories.Abstractions.Base;
using Meetup.Infrastructure.EntityFramework;

namespace Repositories.Implementations.EF;

public class EfRepository<TEntity, TId>(ApplicationDbContext context)
    : IRepository<TEntity, TId>
    where TEntity : Entity<TId>
    where TId : struct, IEquatable<TId>
{
    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
        => await (asNoTracking ? context.Set<TEntity>().AsNoTracking() : context.Set<TEntity>())
            .ToListAsync(cancellationToken);

    public virtual async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken)
        => await context.Set<TEntity>().FindAsync([id], cancellationToken);

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        await context.Set<TEntity>().AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        // Если мы только что достали её из базы (GetByIdAsync), она уже отслеживается, 
        // и мы НЕ вызываем Update(), чтобы EF Core сам понял, что новое событие нужно добавить (INSERT).
        if (context.Entry(entity).State == EntityState.Detached)
        {
            context.Set<TEntity>().Update(entity);
        }

        return await context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        context.Set<TEntity>().Remove(entity);
        return await context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(TId id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        return entity is null ? false : await DeleteAsync(entity, cancellationToken);
    }
}
