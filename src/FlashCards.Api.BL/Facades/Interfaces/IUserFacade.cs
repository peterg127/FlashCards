using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using System.Linq.Expressions;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface IUserFacade
{
    IQueryable<UserListModel> GetQuery(UserFilter filter, bool tracking = false);
    Task<UserListModel?> GetByIdAsync(Guid id, bool tracking = false);
    Task<int> GetCountAsync(UserFilter filter, bool tracking = false);
    Task<UserDetailModel> CreateAsync(UserCreateModel model, Guid userId);
    Task<UserDetailModel?> UpdateAsync(UserUpdateModel model, Guid userId);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<List<UserListModel>> SearchAsync(Expression<Func<UserEntity, bool>> predicate);
}