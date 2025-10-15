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
}