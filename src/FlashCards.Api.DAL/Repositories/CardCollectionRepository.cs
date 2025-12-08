using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FlashCards.Api.DAL.Repositories;

public class CardCollectionRepository(FlashCardsDbContext dbContext, IEntityMapper<CardCollectionEntity> entityMapper)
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
}