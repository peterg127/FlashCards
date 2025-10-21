using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class UserEntityMapper : IEntityMapper<UserEntity>
{
    [MapperIgnoreSource(nameof(UserEntity.Id))]
    [MapperIgnoreTarget(nameof(UserEntity.Id))]
    [MapperIgnoreSource(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreTarget(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreSource(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreTarget(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreSource(nameof(UserEntity.CardResults))]
    [MapperIgnoreTarget(nameof(UserEntity.CardResults))]
    public partial void MapToExistingEntity(UserEntity source, UserEntity target);
}