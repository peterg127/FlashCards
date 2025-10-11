using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class UserMapper : IEntityMapper<UserEntity>
{
    [MapperIgnoreSource(nameof(UserEntity.Id))]
    [MapperIgnoreTarget(nameof(UserEntity.Id))]
    [MapperIgnoreSource(nameof(UserEntity.AnswerResult))]
    [MapperIgnoreTarget(nameof(UserEntity.AnswerResult))]
    [MapperIgnoreSource(nameof(UserEntity.CardCollections))]
    [MapperIgnoreTarget(nameof(UserEntity.CardCollections))]
    public partial void MapToExistingEntity(UserEntity source, UserEntity target);
}