using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class CardCollectionForUserEntityMapper : IEntityMapper<CardCollectionForUserEntity>
{
    [MapperIgnoreTarget(nameof(CardCollectionForUserEntity.Id))]
    [MapperIgnoreSource(nameof(CardCollectionForUserEntity.Id))]
    [MapperIgnoreTarget(nameof(CardCollectionForUserEntity.CardCollection))]
    [MapperIgnoreSource(nameof(CardCollectionForUserEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(CardCollectionForUserEntity.User))]
    [MapperIgnoreSource(nameof(CardCollectionForUserEntity.User))]
    public partial void MapToExistingEntity(CardCollectionForUserEntity source, CardCollectionForUserEntity target);
}