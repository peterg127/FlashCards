using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Repositories.Interfaces;

public interface IRepository<TEntity> where TEntity : class, IEntity
{
    Task<TEntity?> GetByIdAsync(Guid id);
    IQueryable<TEntity> Query(bool tracking = false);
    Task<TEntity> InsertAsync(TEntity entity);
    Task<TEntity> UpdateAsync(TEntity sourceEntity);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}