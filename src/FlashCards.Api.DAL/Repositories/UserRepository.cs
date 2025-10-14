using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FlashCards.Api.DAL.Repositories;

public class UserRepository(FlashCardsDbContext dbContext, IEntityMapper<UserEntity> entityMapper) 
    : RepositoryBase<UserEntity>(dbContext, entityMapper)
{
    public IQueryable<UserEntity> GetUsersFilteredQuery(UserFilter filter, bool tracking = false)
    {
        var query = BuildUserQuery(filter, tracking);

        // filtering
        query = query.ApplyRoleEquals(filter);

        // sorting
        var sortFields = new List<string>();

        if (filter.SortByGivenName)
        {
            sortFields.Add(nameof(UserEntity.GivenName));
        }
        if (filter.SortBySurname)
        {
            sortFields.Add(nameof(UserEntity.Surname));
        }

        if (sortFields.Count == 0)
        {
            query = filter.Ascending
                ? query.OrderBy(u => u.GivenName).ThenBy(u => u.Surname).ThenBy(u => u.Id)
                : query.OrderByDescending(u => u.GivenName).ThenByDescending(u => u.Surname).ThenBy(u => u.Id);
        }
        else
        {
            var direction = filter.Ascending ? "ascending" : "descending";
            var sortExpression = string.Join(", ", sortFields.Select(field => $"{field} {direction}")) + $", {nameof(UserEntity.Id)}";

            query = query.OrderBy(sortExpression);
        }

        // pagination
        query.ApplyPagination(filter);

        return query;
    }

    private IQueryable<UserEntity> BuildUserQuery(UserFilter filter, bool tracking)
    {
        var query = Query(tracking);
        if (filter.WithCardResults)
        {
            query = query.Include(u => u.CardResults);
        }
        if (filter.WithCardCollections)
        {
            query = query.Include(u => u.CardCollections).ThenInclude(u => u.CardCollection);
        }
        if (filter.WithLessonResults)
        {
            query = query.Include(u => u.LessonResults);
        }
        return query;
    }
}