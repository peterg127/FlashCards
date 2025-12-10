using FlashCards.Api.DAL.Entities.Interfaces;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common;

namespace FlashCards.Api.BL.Facades;

public class FacadeBase<TRepository, TEntity>(
    TRepository repository)
    where TRepository : IRepository<TEntity> 
    where TEntity : class, IEntity
{
    public async Task ThrowIfWrongOwnerAndNotAdmin(Guid entityId, IList<string> userRoles, Guid creatorId)
    {
        if (userRoles.Contains(UserRoles.Admin))
        {
            return;
        }

        var entity = await repository.GetByIdAsync(entityId);
        if (entity != null && entity.CreatorId != creatorId)
        {
            throw new UnauthorizedAccessException();
        }
    }
}