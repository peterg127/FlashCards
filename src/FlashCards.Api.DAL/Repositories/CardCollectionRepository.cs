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

        //filtering
        query = query.FilterByCurrentlyAvailableCollections(filter);
        query = query.FilterByDate(filter);
        query = query.FilterByCardQuestionType(filter);
        query = query.FilterByCardAnswerType(filter);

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
                ? query.OrderBy(c => c.Title).ThenBy(c => c.Id)
                : query.OrderByDescending(c => c.Title).ThenByDescending(c => c.Id);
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
            query = query.Include(c => c.Cards);
        }

        if (filter.WithCreator)
        {
            query = query.Include(u => u.Creator);
        }
        if (filter.WithUsersAttendedLectures)
        {
            query = query.Include(c => c.Lectures)
                         .ThenInclude(l => l.User);
        }
        return query;
    }

    private static readonly Dictionary<string, string> SortingMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Title", nameof(CardCollectionEntity.Title) },
    };

    public override async Task DeleteAsync(Guid id)
    {
        // Load collection with its cards
        var collection = await dbContext.CardCollection
            .Include(cc => cc.Cards)
            .Include(cc => cc.Lectures)
            .FirstOrDefaultAsync(cc => cc.Id == id);

        if (collection is null)
        {
            throw new KeyNotFoundException($"CardCollection with id '{id}' was not found.");
        }

        // 1. Delete lectures for this collection
        //    This will cascade-delete CardResults via LectureId
        if (collection.Lectures.Count > 0)
        {
            dbContext.Lectures.RemoveRange(collection.Lectures);
        }

        // 2. Delete all cards via CardRepository (each removes its CardResults via CardId)
        var cardIds = collection.Cards.Select(c => c.Id).ToList();

        foreach (var cardId in cardIds)
        {
            await cardRepository.DeleteAsync(cardId);
        }

        // 3. Delete the collection itself
        dbContext.CardCollection.Remove(collection);

        // 4. Persist changes
        await dbContext.SaveChangesAsync();
    }
}