using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.Lecture;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;

[Mapper]
public static partial class LectureMapper
{
    [MapperIgnoreSource(nameof(LectureEntity.CardCollection))]
    [MapperIgnoreSource(nameof(LectureEntity.User))]
    [MapperIgnoreSource(nameof(LectureEntity.CreatorId))]
    [MapperIgnoreTarget(nameof(LectureDetailModel.CardsPage))]
    public static partial LectureDetailModel MapToDetailModel(this LectureEntity entity);

    [MapperIgnoreTarget(nameof(LectureEntity.Id))]
    [MapperIgnoreTarget(nameof(LectureEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(LectureEntity.User))]
    [MapperIgnoreTarget(nameof(LectureEntity.EndedAt))]
    [MapperIgnoreTarget(nameof(LectureEntity.DurationSeconds))]
    public static partial LectureEntity MapToEntity(this LectureCreateModel model, Guid creatorId);
}