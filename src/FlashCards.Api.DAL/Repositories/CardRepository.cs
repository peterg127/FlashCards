using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FlashCards.Api.DAL.Repositories;

public class CardRepository(FlashCardsDbContext dbContext, IEntityMapper<CardEntity> entityMapper)
    : RepositoryBase<CardEntity>(dbContext, entityMapper), ICardRepository
{
    public IQueryable<CardEntity> GetCardsFilteredQuery(CardFilter filter, bool tracking = false)
    {
        var query = BuildCardQuery(filter, tracking);

        // Filtering
        if (!string.IsNullOrWhiteSpace(filter.QuestionTitle))
        {
            query = query.Where(c =>
                c.QuestionText != null &&
                EF.Functions.Like(c.QuestionText, "%" + filter.QuestionTitle + "%"));
        }

        if (!string.IsNullOrWhiteSpace(filter.Description))
        {
            query = query.Where(c =>
                c.Description != null &&
                EF.Functions.Like(c.Description, "%" + filter.Description + "%"));
        }

        if (filter.CardCollectionId.HasValue && filter.CardCollectionId.Value != Guid.Empty)
        {
            query = query.Where(c => c.CardCollectionId == filter.CardCollectionId.Value);
        }

        // Sorting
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
                ? query.OrderBy(c => c.QuestionText).ThenBy(c => c.Id)
                : query.OrderByDescending(c => c.QuestionText).ThenBy(c => c.Id);
        }
        else
        {
            var direction = filter.Ascending ? "ascending" : "descending";
            var sortExpression = string.Join(", ", sortFields.Select(field => $"{field} {direction}")) + $", {nameof(CardEntity.Id)}";

            query = query.OrderBy(sortExpression);
        }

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

    private static readonly Dictionary<string, string> SortingMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "questionText", nameof(CardEntity.QuestionText) },
        { "description", nameof(CardEntity.Description) },
        { "answerType", nameof(CardEntity.AnswerType) },
        { "questionType", nameof(CardEntity.QuestionType) },
    };

    public override async Task DeleteAsync(Guid id)
    {
        var card = await dbContext.Cards
            .SingleOrDefaultAsync(c => c.Id == id);

        if (card is null)
        {
            throw new KeyNotFoundException($"Card with id '{id}' was not found.");
        }

        // Delete all associated CardResults first
        var cardResults = await dbContext.CardResults
            .Where(cr => cr.CardId == id)
            .ToListAsync();

        if (cardResults.Any())
        {
            dbContext.CardResults.RemoveRange(cardResults);
        }

        dbContext.Cards.Remove(card);

        await dbContext.SaveChangesAsync();
    }

    public async Task<CardEntity?> GetByIdWithDetailsAsync(Guid id, bool tracking = false)
    {
        var query = Query(tracking);
        return await query
            .Include(c => c.CardResults)
            .Include(c => c.CardCollection)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}