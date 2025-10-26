using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;

namespace FlashCards.Api.DAL.Repositories.Interfaces;

public interface ICardResultRepository : IRepository<CardResultEntity>
{
    public IQueryable<CardResultEntity> GetCardResultsFilteredQuery(CardResultFilter filter, bool tracking = false);
}
