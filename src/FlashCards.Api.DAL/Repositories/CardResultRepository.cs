using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL.Repositories;

public class CardResultRepository(FlashCardsDbContext dbContext, IEntityMapper<CardResultEntity> entityMapper) 
    : RepositoryBase<CardResultEntity>(dbContext, entityMapper), ICardResultRepository
{
    public IQueryable<CardResultEntity> GetCardResultsFilteredQuery(CardResultFilter filter, bool tracking = false)
    {
        var query = BuildCardResultQuery(filter, tracking);
        
        return query;
    }

    private IQueryable<CardResultEntity> BuildCardResultQuery(CardResultFilter filter, bool tracking)
    {
        var query = Query(tracking);
        if (filter.WithCard)
        {
            query = query.Include(c => c.Card);
        }
        if (filter.WithUser)
        {
            query = query.Include(c => c.User);
        }
        if (filter.WithLecture)
        {
            query = query.Include(c => c.Lecture);
        }
        return query;
    }
}