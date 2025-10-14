using FlashCards.Api.DAL.Entities.Interfaces;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FlashCards.Api.DAL.Repositories;

public class RepositoryBase<TEntity>(FlashCardsDbContext dbContext, IEntityMapper<TEntity> entityMapper)
    : IRepository<TEntity>
    where TEntity : class, IEntity
{
    protected readonly FlashCardsDbContext dbContext = dbContext;
    protected readonly IEntityMapper<TEntity> entityMapper = entityMapper;

    public async Task<TEntity?> GetByIdAsync(Guid id)
        => await dbContext.Set<TEntity>().FindAsync(id).ConfigureAwait(false);

    public IQueryable<TEntity> Query(bool tracking = false)
        => tracking ? dbContext.Set<TEntity>() : dbContext.Set<TEntity>().AsNoTracking();

    public async Task<TEntity> InsertAsync(TEntity entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity), "Entity cannot be null");
        var createdEntity = await dbContext.Set<TEntity>().AddAsync(entity).ConfigureAwait(false);
        await dbContext.SaveChangesAsync();
        return createdEntity.Entity;
    }

    public async Task<TEntity> UpdateAsync(TEntity sourceEntity)
    {
        var targetEntity = await GetByIdAsync(sourceEntity.Id);
        if (targetEntity is null)
            throw new KeyNotFoundException($"Entity with ID {sourceEntity.Id} not found");

        entityMapper.MapToExistingEntity(sourceEntity, targetEntity);
        await dbContext.SaveChangesAsync();
        return targetEntity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is null)
            throw new KeyNotFoundException($"Entity with ID {id} not found");

        dbContext.Set<TEntity>().Remove(entity);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(Guid id)
        => await dbContext.Set<TEntity>().AnyAsync(entity => entity.Id == id);

    public async Task<List<TEntity>> Search(Expression<Func<TEntity, bool>> expr)
        => await dbContext.Set<TEntity>()
            .Where(expr)
            .ToListAsync();
}