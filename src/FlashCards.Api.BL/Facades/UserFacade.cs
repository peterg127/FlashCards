using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using FlashCards.Api.DAL.Repositories.Extensions;

namespace FlashCards.Api.BL.Facades;

public class UserFacade(IUserRepository userRepository) : IUserFacade
{
    public Task<List<UserListModel>> GetAllAsync(UserFilter filter, bool tracking = false)
    {
        var query =  userRepository
            .GetUsersFilteredQuery(filter, tracking)
            .ApplyPagination(filter)
            .ProjectToListModel();
        return query.ToListAsync();
    }

    public async Task<UserDetailModel?> GetByIdAsync(Guid id, Guid userId)
    {
        // Create a filter that includes created collections
        var filter = new UserFilter { WithCreatedCollections = true };
        var query = userRepository.GetUsersFilteredQuery(filter, tracking: false);
        var entity = await query.FirstOrDefaultAsync(u => u.Id == id);
        
        return entity?.MapToDetailModel(userId);
    }

    public async Task<int> GetCountAsync(UserFilter filter, bool tracking = false)
        => await userRepository
            .GetUsersFilteredQuery(filter, tracking)
            .CountAsync()
            .ConfigureAwait(false);

    public async Task<UserDetailModel> CreateAsync(UserCreateModel model, Guid userId)
    {
        var entity = model.MapToEntity(Guid.Empty);
        var createdEntity = await userRepository.InsertAsync(entity);
        return createdEntity.MapToDetailModel(userId);
    }

    public async Task<UserDetailModel?> UpdateAsync(UserUpdateModel model, Guid userId)
    {
        var entity = await userRepository.GetByIdAsync(model.Id);
        if (entity is null) return null;

        model.MapToEntity(entity);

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
            EF.Functions.Like(u.GivenName, "%" + namePart + "%") ||
            EF.Functions.Like(u.Surname, "%" + namePart + "%")
        );

    private async Task<List<UserListModel>> SearchInternalAsync(Expression<Func<UserEntity, bool>> predicate)
    {
        var query = userRepository.SearchQuery(predicate);
        return await query.ProjectToListModel().ToListAsync();
    }
}
