using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.User;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;

[Mapper]
public static partial class UserMapper
{
    // Get list
    public static partial IQueryable<UserListModel> ProjectToListModel(this IQueryable<UserEntity> query);

    [MapperIgnoreSource(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreSource(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreSource(nameof(UserEntity.CreatorId))]
    private static partial UserListModel Map(UserEntity entity);

    // Get detail

    [MapperIgnoreSource(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreSource(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreTarget(nameof(UserDetailModel.CreatedCollections))]
    [MapperIgnoreSource(nameof(UserEntity.CreatorId))]
    internal static partial UserDetailModel MapToDetailModelInternal(this UserEntity entity);

    public static UserDetailModel MapToDetailModel(this UserEntity entity, Guid currentUserId)
    {
        var model = entity.MapToDetailModelInternal();
        
        model.CreatedCollections = entity.CreatedCollections
            .AsQueryable()
            .ProjectToListModel(currentUserId)
            .ToList();

        return model;
    }

    // POST create
    [MapperIgnoreTarget(nameof(UserEntity.Id))]
    [MapperIgnoreTarget(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreTarget(nameof(UserEntity.CreatedCollections))]
    public static partial UserEntity MapToEntity(this UserCreateModel model, Guid creatorId);

    public static UserEntity MapToEntity(this UserUpdateModel model, UserEntity target)
    {
        target.Id = model.Id;
        target.GivenName = model.GivenName;
        target.Surname = model.Surname;
        target.Role = model.Role;
        target.PhotoUrl = model.PhotoUrl;

        return target;
    }
}