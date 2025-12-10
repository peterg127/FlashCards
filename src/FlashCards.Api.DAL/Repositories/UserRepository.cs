using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace FlashCards.Api.DAL.Repositories;

public class UserRepository(
    FlashCardsDbContext dbContext, 
    IEntityMapper<UserEntity> entityMapper,
    ICardCollectionRepository cardCollectionRepository) 
    : RepositoryBase<UserEntity>(dbContext, entityMapper), IUserRepository
{

    public IQueryable<UserEntity> GetUsersFilteredQuery(UserFilter filter, bool tracking = false)
    {
        var query = BuildUserQuery(filter, tracking);

        // filtering
        query = query.ApplyRoleEquals(filter);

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
                ? query.OrderBy(u => u.GivenName).ThenBy(u => u.Surname).ThenBy(u => u.Id)
                : query.OrderByDescending(u => u.GivenName).ThenByDescending(u => u.Surname).ThenBy(u => u.Id);
        }
        else
        {
            var direction = filter.Ascending ? "ascending" : "descending";
            var sortExpression = string.Join(", ", sortFields.Select(field => $"{field} {direction}")) + $", {nameof(UserEntity.Id)}";

            query = query.OrderBy(sortExpression);
        }

        return query;
    }

    private IQueryable<UserEntity> BuildUserQuery(UserFilter filter, bool tracking)
    {
        var query = Query(tracking);

        if (filter.WithAttendedLectures)
        {
            query = query.Include(u => u.AttendedLectures).ThenInclude(u => u.CardCollection);
        }
        if (filter.WithCreatedCollections)
        {
            query = query.Include(u => u.CreatedCollections);
        }
        return query;
    }

    private static readonly Dictionary<string, string> SortingMappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "givenName", nameof(UserEntity.GivenName) },
        { "surname", nameof(UserEntity.Surname) },
        { "role", nameof(UserEntity.Role) },
    };

    public override async Task DeleteAsync(Guid id)
    {
        var user = await dbContext.Users
            .Include(u => u.AttendedLectures)
            .Include(u => u.CreatedCollections)
            .SingleOrDefaultAsync(u => u.Id == id);

        if (user is null)
        {
            throw new KeyNotFoundException($"User with id '{id}' was not found.");
        }

        // delete lectures owned by this user
        if (user.AttendedLectures.Count > 0)
        {
            dbContext.Lectures.RemoveRange(user.AttendedLectures);
        }

        // delete created collections via CardCollectionRepository (will cascade to cards/lectures as that repo defines)
        if (user.CreatedCollections.Count > 0)
        {
            foreach (var collection in user.CreatedCollections.ToList())
            {
                await cardCollectionRepository.DeleteAsync(collection.Id);
            }
        }

        dbContext.Users.Remove(user);

        await dbContext.SaveChangesAsync();
    }
}