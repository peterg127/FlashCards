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
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Users))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Users))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.LessonResults))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.LessonResults))]
    public partial void MapToExistingEntity(CardCollectionEntity source, CardCollectionEntity target);
}