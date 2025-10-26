using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;

namespace FlashCards.Api.DAL.Repositories.Interfaces;

public interface IUserRepository : IRepository<UserEntity>
{
    public IQueryable<UserEntity> GetUsersFilteredQuery(UserFilter filter, bool tracking = false);
}
