using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Api.BL.Facades;

public interface IUserFacade
{
    Task<List<UserListModel>> GetAllAsync(
        int? page = null,
        int? pageSize = null,
        bool? ascending = null,
        string? roleEquals = null,
        string[]? sortFields = null);

    Task<UserDetailModel?> GetByIdAsync(Guid id);

    Task<UserListModel> CreateAsync(UserCreateModel model);

    Task<UserListModel?> UpdateAsync(UserUpdateModel model);

    Task<bool> DeleteAsync(Guid id);
}