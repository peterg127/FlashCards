using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class CardCollectionEntityMapper : IEntityMapper<CardCollectionEntity>
{
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Id))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Id))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Lectures))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Lectures))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Creator))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Creator))]
    public partial void MapToExistingEntity(CardCollectionEntity source, CardCollectionEntity target);
}