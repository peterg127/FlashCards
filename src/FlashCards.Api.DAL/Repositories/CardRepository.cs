using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;
using System.Threading;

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

    public override async Task DeleteAsync(Guid id)
    {
        var cardResults = await dbContext.CardResults
            .Where(cr => cr.CardId == id)
            .ToListAsync();

        if (cardResults.Count > 0)
        {
            dbContext.CardResults.RemoveRange(cardResults);
        }

        var card = await dbContext.Cards.FirstOrDefaultAsync(c => c.Id == id);
        if (card is null)
        {
            throw new KeyNotFoundException($"Card with id '{id}' was not found.");
        }

        dbContext.Cards.Remove(card);

        await dbContext.SaveChangesAsync();
    }

    public async Task<CardEntity?> GetByIdWithDetailsAsync(Guid id, bool tracking = false)
    {
        IQueryable<CardEntity> query = dbContext.Cards;

        if (!tracking)
        {
            query = query.AsNoTracking();
        }

        return await query
            .Include(c => c.CardResults)
            .Include(c => c.CardCollection)
            .SingleOrDefaultAsync(c => c.Id == id)
            .ConfigureAwait(false);
    }
}