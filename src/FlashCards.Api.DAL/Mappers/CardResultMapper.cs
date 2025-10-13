using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class CardResultMapper : IEntityMapper<CardResultEntity>
{
    [MapperIgnoreSource(nameof(CardResultEntity.Id))]
    [MapperIgnoreTarget(nameof(CardResultEntity.Id))]
    [MapperIgnoreSource(nameof(CardResultEntity.Card))]
    [MapperIgnoreTarget(nameof(CardResultEntity.Card))]
    [MapperIgnoreSource(nameof(CardResultEntity.User))]
    [MapperIgnoreTarget(nameof(CardResultEntity.User))]
    [MapperIgnoreSource(nameof(CardResultEntity.UserLessonResult))]
    [MapperIgnoreTarget(nameof(CardResultEntity.UserLessonResult))]
    public partial void MapToExistingEntity(CardResultEntity source, CardResultEntity target);
}
