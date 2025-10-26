using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface IUserFacade
{
    //Task<List<UserListModel>> GetAllAsync(
    //    int? page = null,
    //    int? pageSize = null,
    //    bool? ascending = null,
    //    string? roleEquals = null,
    //    string[]? sortFields = null);

    Task<UserDetailModel?> GetByIdAsync(Guid id);

    Task<UserDetailModel> CreateAsync(UserCreateModel model, Guid userId);

    Task<UserDetailModel?> UpdateAsync(UserUpdateModel model, Guid userId);

    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}