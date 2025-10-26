using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FlashCards.Api.BL.Facades;

public class UserFacade(IUserRepository userRepository) : IUserFacade
{
    public IQueryable<UserListModel> GetQuery(UserFilter filter, bool tracking = false)
        => userRepository
            .GetUsersFilteredQuery(filter, tracking)
            .ProjectToListModel();
    public async Task<UserListModel?> GetByIdAsync(Guid id,  bool tracking = false)
        => await userRepository
            .Query(tracking)
            .Where(i => i.Id == id)
            .ProjectToListModel()
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);

    public async Task<int> GetCountAsync(UserFilter filter, bool tracking = false)
        => await userRepository
            .GetUsersFilteredQuery(filter, tracking)
            .CountAsync()
            .ConfigureAwait(false);

    public async Task<UserDetailModel> CreateAsync(UserCreateModel model, Guid userId)
    {
        var entity = model.MapToItemEntity();
        var createdEntity = await userRepository.InsertAsync(entity);
        return createdEntity.MapToDetailModel(userId);
    }

    public async Task<UserDetailModel?> UpdateAsync(UserUpdateModel model, Guid userId)
    {
        if (!await userRepository.ExistsAsync(model.Id)) return null;
        var entity = model.MapToItemEntity();
        var updatedEntity = await userRepository.UpdateAsync(entity);
        return updatedEntity.MapToDetailModel(userId);
    }

    public async Task<bool> ExistsAsync(Guid id)
        => await userRepository.ExistsAsync(id);

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await userRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await userRepository.DeleteAsync(id);
        return true;
    }

    public async Task<List<UserListModel>> SearchByNameAsync(string namePart)
        => await SearchInternalAsync(u =>
            u.GivenName.Contains(namePart, StringComparison.OrdinalIgnoreCase) ||
            u.Surname.Contains(namePart, StringComparison.OrdinalIgnoreCase));

    private async Task<List<UserListModel>> SearchInternalAsync(Expression<Func<UserEntity, bool>> predicate)
    {
        var query = userRepository.SearchQuery(predicate);
        return await query.ProjectToListModel().ToListAsync();
    }
}
