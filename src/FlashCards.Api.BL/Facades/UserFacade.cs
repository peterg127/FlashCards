using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.User;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FlashCards.Api.BL.Facades;

public class UserFacade(UserRepository userRepository) : IUserFacade
{
    //public async Task<List<UserListModel>> GetAllAsync(
    //    int? page = null,
    //    int? pageSize = null,
    //    bool? ascending = null,
    //    string? roleEquals = null,
    //    string[]? sortFields = null)
    //{
    //    var filter = new UserFilter
    //    {
    //        Page = page ?? 1,
    //        PageSize = pageSize ?? 10,
    //        Ascending = ascending ?? true,
    //        RoleEquals = roleEquals,
    //        SortFields = sortFields?.ToList() ?? new List<string>()
    //    };

    //    var query = userRepository.GetUsersFilteredQuery(filter, tracking: false);
    //    var entities = await query.ToListAsync();

    //    return UserMapper.ToListModels(entities);
    //}

    public async Task<UserDetailModel?> GetByIdAsync(Guid id)
    {
        var entity = await userRepository.GetByIdAsync(id);
        return entity?.MapToDetailModel(id);
    }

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

    public async Task<List<UserListModel>> SearchAsync(Expression<Func<UserEntity, bool>> predicate)
    {
        var query = userRepository.SearchQuery(predicate);
        return await query.ProjectToListModel().ToListAsync(); 
    }
}
