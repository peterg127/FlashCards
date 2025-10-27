using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Mappers.Interfaces;

public interface IEntityMapper<in TEntity>
    where TEntity : IEntity
{
    void MapToExistingEntity(TEntity source, TEntity target);
}