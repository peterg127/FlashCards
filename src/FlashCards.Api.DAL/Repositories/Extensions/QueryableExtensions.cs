using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Api.DAL.Repositories.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<TEntity> ApplyPagination<TEntity>(this IQueryable<TEntity> query, IFilterObject filter)
    {
        return query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize);
    }
    public static IQueryable<UserEntity> ApplyRoleEquals(this IQueryable<UserEntity> query, UserFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.RoleEquals)) return query;

        var role = filter.RoleEquals.Trim();
        query = query.Where(u => string.Equals(u.Role, role, StringComparison.OrdinalIgnoreCase));
        return query;
    }

    public static IQueryable<CardCollectionEntity> FilterByCurrentlyAvailableCollections(
        this IQueryable<CardCollectionEntity> query, CardCollectionFilter filter)
    {
        if (!filter.FilterAvailableCollections) return query;

        var currentTime = DateTime.UtcNow;
        query = query.Where(c => currentTime >= c.CardsStartTime && currentTime <= c.CardsEndTime);

        return query;
    }

    public static IQueryable<CardCollectionEntity> FilterByDate(
        this IQueryable<CardCollectionEntity> query, CardCollectionFilter filter)
    {
        if (filter is {CardsStartTime: not null, CardsEndTime: not null} && filter.CardsStartTime > filter.CardsEndTime)
        {
            throw new ArgumentException("CardsStartTime cannot be later than CardsEndTime.");
        }
       
        if (filter.CardsStartTime.HasValue)
        {
            query = query.Where(c => c.CardsStartTime >= filter.CardsStartTime);
        }

        if (filter.CardsEndTime.HasValue)
        {
            query = query.Where(c => c.CardsEndTime <= filter.CardsEndTime);
        }

        return query;
    }

    public static IQueryable<CardCollectionEntity> FilterByCardQuestionType(
        this IQueryable<CardCollectionEntity> query, CardCollectionFilter filter)
    {
        if (filter.FilterByCardQuestionType == null) return query;

        var questionType = filter.FilterByCardQuestionType.Value;
        query = query.Where(c => c.Cards.Any(card => card.QuestionType == questionType));

        return query;
    }
    public static IQueryable<CardCollectionEntity> FilterByCardAnswerType(
        this IQueryable<CardCollectionEntity> query, CardCollectionFilter filter)
    {
        if (filter.FilterByAnswerType == null) return query;
        
        var answerType = filter.FilterByAnswerType.Value;
        query = query.Where(c => c.Cards.Any(card => card.AnswerType == answerType));

        return query;
    }
}