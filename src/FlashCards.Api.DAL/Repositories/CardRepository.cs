using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL.Repositories;

public class CardRepository(FlashCardsDbContext dbContext, IEntityMapper<CardEntity> entityMapper) 
    : RepositoryBase<CardEntity>(dbContext, entityMapper), ICardRepository
{
    public IQueryable<CardEntity> GetCardsFilteredQuery(CardFilter filter, bool tracking = false)
    {
        var query = BuildCardQuery(filter, tracking);
        
        return query;
    }

    private IQueryable<CardEntity> BuildCardQuery(CardFilter filter, bool tracking)
    {
        var query = Query(tracking);
        if (filter.WithCardResult)
        {
            query = query.Include(c => c.CardResults);
        }
        if (filter.WithCardCollections)
        {
            query = query.Include(c => c.CardCollection);
        }
        return query;
    }
}