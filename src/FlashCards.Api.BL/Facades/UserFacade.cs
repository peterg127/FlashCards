using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class UserFacade : IUserFacade
{
    private readonly UserMapper mapper;
    private readonly UserRepository userRepository;

    public UserFacade(UserMapper mapper, UserRepository userRepository)
    {
        this.mapper = mapper;
        this.userRepository = userRepository;
    }

    public async Task<List<UserListModel>> GetAllAsync(
        int? page = null,
        int? pageSize = null,
        bool? ascending = null,
        string? roleEquals = null,
        string[]? sortFields = null)
    {
        var filter = new UserFilter
        {
            Page = page ?? 1,
            PageSize = pageSize ?? 10,
            Ascending = ascending ?? true,
            RoleEquals = roleEquals,
            SortFields = sortFields?.ToList() ?? new List<string>()
        };

        var query = userRepository.GetUsersFilteredQuery(filter, tracking: false);
        var entities = await query.ToListAsync();

        return mapper.ToListModels(entities);
    }

    public async Task<UserDetailModel?> GetByIdAsync(Guid id)
    {

        var entity = await userRepository.GetByIdAsync(id);

        if (entity is null)
            return null;

        return mapper.ToDetailModel(entity);
    }

    public async Task<UserListModel> CreateAsync(UserCreateModel model)
    {
        var entity = mapper.ToEntity(model);
        var createdEntity = await userRepository.InsertAsync(entity);
        return mapper.ToListModel(createdEntity);
    }

    public async Task<UserListModel?> UpdateAsync(UserUpdateModel model)
    {
        var entity = await userRepository.GetByIdAsync(model.Id);
        if (entity is null)
            return null;

        mapper.UpdateEntity(model, entity);

        var updatedEntity = await userRepository.UpdateAsync(entity);
        return mapper.ToListModel(updatedEntity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await userRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await userRepository.DeleteAsync(id);
        return true;
    }
}
