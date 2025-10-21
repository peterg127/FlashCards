using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.User;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;

[Mapper]
public partial class UserMapper
{

    [MapperIgnoreSource(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreSource(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreSource(nameof(UserEntity.CardResults))]
    public partial UserListModel ToListModel(UserEntity entity);
    public partial List<UserListModel> ToListModels(IEnumerable<UserEntity> entities);

    public partial UserDetailModel ToDetailModel(UserEntity entity);


    [MapperIgnoreTarget(nameof(UserEntity.Id))]
    [MapperIgnoreTarget(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreTarget(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreTarget(nameof(UserEntity.CardResults))]
    public partial UserEntity ToEntity(UserCreateModel model);


    [MapperIgnoreTarget(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreTarget(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreTarget(nameof(UserEntity.CardResults))]
    public partial void UpdateEntity(UserUpdateModel model, UserEntity entity);

}