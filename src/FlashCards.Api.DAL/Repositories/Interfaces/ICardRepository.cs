using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;

namespace FlashCards.Api.DAL.Repositories.Interfaces;

public interface ICardRepository : IRepository<CardEntity>
{
    IQueryable<CardEntity> GetCardsFilteredQuery(CardFilter filter, bool tracking = false);
    Task<CardEntity?> GetByIdWithDetailsAsync(Guid id, bool tracking = false);
}
