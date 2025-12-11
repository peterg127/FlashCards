using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;

namespace FlashCards.Api.DAL.Repositories.Interfaces;

public interface ICardCollectionRepository : IRepository<CardCollectionEntity>
{
    IQueryable<CardCollectionEntity> GetCardCollectionFilteredQuery(CardCollectionFilter filter, bool tracking = false);
    Task<CardCollectionEntity?> GetByIdWithDetailsAsync(Guid id, bool tracking = false);
}
