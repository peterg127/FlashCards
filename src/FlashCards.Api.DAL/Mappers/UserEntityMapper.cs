using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class UserMapper : IEntityMapper<UserEntity>
{
    [MapperIgnoreSource(nameof(UserEntity.Id))]
    [MapperIgnoreTarget(nameof(UserEntity.Id))]
    [MapperIgnoreSource(nameof(UserEntity.CardResults))]
    [MapperIgnoreTarget(nameof(UserEntity.CardResults))]
    [MapperIgnoreSource(nameof(UserEntity.CardCollections))]
    [MapperIgnoreTarget(nameof(UserEntity.CardCollections))]
    [MapperIgnoreSource(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreTarget(nameof(UserEntity.CreatedCollections))]
    public partial void MapToExistingEntity(UserEntity source, UserEntity target);
}