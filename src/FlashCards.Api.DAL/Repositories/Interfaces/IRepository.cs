using FlashCards.Api.DAL.Entities.Interfaces;
using System.Linq.Expressions;

namespace FlashCards.Api.DAL.Repositories.Interfaces;

public interface IRepository<TEntity> where TEntity : class, IEntity
{
    Task<TEntity?> GetByIdAsync(Guid id);
    IQueryable<TEntity> Query(bool tracking = false);
    Task<TEntity> InsertAsync(TEntity entity);
    Task<TEntity> UpdateAsync(TEntity sourceEntity);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    IQueryable<TEntity> SearchQuery(Expression<Func<TEntity, bool>> expr);
}