using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class CardCollectionForUserEntityMapper : IEntityMapper<LectureEntity>
{
    [MapperIgnoreTarget(nameof(LectureEntity.Id))]
    [MapperIgnoreSource(nameof(LectureEntity.Id))]
    [MapperIgnoreTarget(nameof(LectureEntity.CardCollection))]
    [MapperIgnoreSource(nameof(LectureEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(LectureEntity.User))]
    [MapperIgnoreSource(nameof(LectureEntity.User))]
    public partial void MapToExistingEntity(LectureEntity source, LectureEntity target);
}