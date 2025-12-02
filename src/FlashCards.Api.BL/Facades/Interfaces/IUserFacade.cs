using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface IUserFacade
{
    Task<List<UserListModel>> GetAllAsync(UserFilter filter, bool tracking = false);
    Task<UserDetailModel?> GetByIdAsync(Guid id, Guid userId);
    Task<int> GetCountAsync(UserFilter filter, bool tracking = false);
    Task<UserDetailModel> CreateAsync(UserCreateModel model, Guid userId);
    Task<UserDetailModel?> UpdateAsync(UserUpdateModel model, Guid userId);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<List<UserListModel>> SearchByNameAsync(string namePart);
}