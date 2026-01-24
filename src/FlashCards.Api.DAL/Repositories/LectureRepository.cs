using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FlashCards.Api.DAL.Repositories;

public class LectureRepository(
    FlashCardsDbContext dbContext,
    IEntityMapper<LectureEntity> entityMapper)
    : RepositoryBase<LectureEntity>(dbContext, entityMapper), ILectureRepository
{
    public IQueryable<LectureEntity> GetLecturesFilteredQuery(LectureFilter filter, bool tracking = false)
    {
        var query = BuildLectureQuery(filter, tracking);

        // Filtering
        if (filter.IsCompleted.HasValue)
        {
            query = query.Where(l => l.IsCompleted == filter.IsCompleted.Value);
        }

        if (filter.StartedAtFrom.HasValue)
        {
            query = query.Where(l => l.StartedAt >= filter.StartedAtFrom.Value);
        }

        if (filter.StartedAtTo.HasValue)
        {
            query = query.Where(l => l.StartedAt <= filter.StartedAtTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.CardCollectionTitle))
        {
            query = query.Where(l =>
                l.CardCollection != null &&
                EF.Functions.Like(l.CardCollection.Title, "%" + filter.CardCollectionTitle + "%"));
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
                ? query.OrderBy(l => l.StartedAt).ThenBy(l => l.Id)
                : query.OrderByDescending(l => l.StartedAt).ThenBy(l => l.Id);
        }
        else
        {
            var direction = filter.Ascending ? "ascending" : "descending";
            var sortExpression = string.Join(", ", sortFields.Select(field => $"{field} {direction}")) + $", {nameof(LectureEntity.Id)}";

            query = query.OrderBy(sortExpression);
        }

        return query;
    }

    private IQueryable<LectureEntity> BuildLectureQuery(LectureFilter filter, bool tracking)
    {
        var query = Query(tracking);

        if (filter.WithCardsInCardCollection)
        {
            query = query.Include(l => l.CardCollection)
                .ThenInclude(cc => cc.Cards);
        }
        else
        {
            query = query.Include(l => l.CardCollection);
        }

        return query;
    }

    private static readonly Dictionary<string, string> SortingMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "startedAt", nameof(LectureEntity.StartedAt) },
        { "isCompleted", nameof(LectureEntity.IsCompleted) },
        { "durationSeconds", nameof(LectureEntity.DurationSeconds) },
    };

    public override async Task DeleteAsync(Guid id)
    {
        var lecture = await dbContext.Lectures
            .SingleOrDefaultAsync(l => l.Id == id);

        if (lecture is null)
        {
            throw new KeyNotFoundException($"Lecture with id '{id}' was not found.");
        }

        dbContext.Lectures.Remove(lecture);

        await dbContext.SaveChangesAsync();
    }
}