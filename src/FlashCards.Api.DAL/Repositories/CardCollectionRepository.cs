using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FlashCards.Api.DAL.Repositories;

public class CardCollectionRepository(
    FlashCardsDbContext dbContext, 
    IEntityMapper<CardCollectionEntity> entityMapper,
    ICardRepository cardRepository) 
    : RepositoryBase<CardCollectionEntity>(dbContext, entityMapper), ICardCollectionRepository
{
    public IQueryable<CardCollectionEntity> GetCardCollectionFilteredQuery(CardCollectionFilter filter, bool tracking = false)
    {
        var query = BuildCardCollectionQuery(filter, tracking);

        // filtering
        if (filter.FilterAvailableCollections)
        {
            query = query.Where(cc =>
                cc.CardsStartTime <= DateTime.UtcNow &&
                cc.CardsEndTime >= DateTime.UtcNow);
        }

        if (filter.CardsStartTime.HasValue && filter.CardsEndTime.HasValue)
        {
            query = query.Where(cc =>
                cc.CardsStartTime >= filter.CardsStartTime &&
                cc.CardsStartTime <= filter.CardsEndTime);
        }

        if (filter.FilterByCardQuestionType.HasValue)
        {
            query = query.Where(cc =>
                cc.Cards.Any(c => c.QuestionType == filter.FilterByCardQuestionType.Value));
        }

        if (filter.FilterByAnswerType.HasValue)
        {
            query = query.Where(cc =>
                cc.Cards.Any(c => c.AnswerType == filter.FilterByAnswerType.Value));
        }

        // sorting
        var sortFields = new List<string>();
        
        if (filter.SortFields != null)
        {
            sortFields.AddRange(from field in filter.SortFields 
                where SortingMappings.ContainsKey(field) 
                select SortingMappings[field]);
        }

        if (sortFields.Count == 0)
        {
            query = filter.Ascending
                ? query.OrderBy(cc => cc.Title).ThenBy(cc => cc.Id)
                : query.OrderByDescending(cc => cc.Title).ThenBy(cc => cc.Id);
        }
        else
        {
            var direction = filter.Ascending ? "ascending" : "descending";
            var sortExpression = string.Join(", ", sortFields.Select(field => $"{field} {direction}")) + $", {nameof(CardCollectionEntity.Id)}";

            query = query.OrderBy(sortExpression);
        }

        return query;
    }

    private IQueryable<CardCollectionEntity> BuildCardCollectionQuery(CardCollectionFilter filter, bool tracking)
    {
        var query = Query(tracking);

        if (filter.WithCards)
        {
            query = query.Include(cc => cc.Cards);
        }

        if (filter.WithCreator)
        {
            query = query.Include(cc => cc.Creator);
        }

        if (filter.WithUsersAttendedLectures)
        {
            query = query.Include(cc => cc.Lectures);
        }

        return query;
    }

    private static readonly Dictionary<string, string> SortingMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "title", nameof(CardCollectionEntity.Title) },
        { "cardsStartTime", nameof(CardCollectionEntity.CardsStartTime) },
        { "cardsEndTime", nameof(CardCollectionEntity.CardsEndTime) },
    };

    public override async Task DeleteAsync(Guid id)
    {
        var cardCollection = await dbContext.CardCollection
            .Include(cc => cc.Cards)
            .SingleOrDefaultAsync(cc => cc.Id == id);

        if (cardCollection is null)
        {
            throw new KeyNotFoundException($"Card collection with id '{id}' was not found.");
        }

        // Delete all cards in this collection
        if (cardCollection.Cards.Count > 0)
        {
            dbContext.Cards.RemoveRange(cardCollection.Cards);
        }

        dbContext.CardCollection.Remove(cardCollection);

        await dbContext.SaveChangesAsync();
    }

    public async Task<CardCollectionEntity?> GetByIdWithDetailsAsync(Guid id, bool tracking = false)
    {
        var query = Query(tracking);
        return await query
            .Include(cc => cc.Cards)
            .Include(cc => cc.Creator)
            .Include(cc => cc.Lectures)
            .FirstOrDefaultAsync(cc => cc.Id == id);
    }
}