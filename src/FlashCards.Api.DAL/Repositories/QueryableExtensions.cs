using FlashCards.Common.Objects.FilterObjects.Interfaces;

namespace FlashCards.Api.DAL.Repositories;

public static class QueryableExtensions
{
    public static IQueryable<TEntity> ApplyPagination<TEntity>(this IQueryable<TEntity> query, IFilterObject filter)
    {
        return query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize);
    }
}