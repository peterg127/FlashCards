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
    [MapperIgnoreSource(nameof(UserEntity.CardResults))]
    private static partial UserListModel Map(UserEntity entity);

    // Get detail

    [MapperIgnoreSource(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreSource(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreTarget(nameof(UserDetailModel.CreatedCollections))]
    [MapperIgnoreSource(nameof(UserEntity.CardResults))]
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
    [MapperIgnoreTarget(nameof(UserEntity.CardResults))]
    public static partial UserEntity MapToItemEntity(this UserCreateModel model);

    // PUT update
    [MapperIgnoreTarget(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreTarget(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreTarget(nameof(UserEntity.CardResults))]
    public static partial UserEntity MapToItemEntity(this UserUpdateModel model);
}