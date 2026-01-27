using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlashCards.Common.Objects.Models.User;

namespace FlashCards.Web.BL.Facades;

public class UserFacade(IUserApiClient apiClient)
{
    public Task<ICollection<UserListModel>> GetAllAsync(
        int? page = null,
        int? pageSize = null,
        bool? ascending = null,
        string? roleEquals = null,
        IEnumerable<string>? sortFields = null)
        => apiClient.UsersGetAsync(
            page,
            pageSize,
            ascending,
            roleEquals,
            sortFields);

    public Task<UserDetailModel?> GetByIdAsync(Guid id)
        => apiClient.UsersGetAsync(id);

    public Task<UserDetailModel> UpdateAsync(UserUpdateModel model)
        => apiClient.UsersPutAsync(model.Id, model);

    public Task DeleteAsync(Guid id)
        => apiClient.UsersDeleteAsync(id);

    public Task<ICollection<UserListModel>> SearchAsync(
        string? namePart)
        => apiClient.SearchAsync(namePart ?? string.Empty);
}
