using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.Lecture;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;

[Mapper]
public static partial class LectureMapper
{
    [MapperIgnoreSource(nameof(LectureEntity.CardCollectionId))]
    [MapperIgnoreSource(nameof(LectureEntity.CardCollection))]
    [MapperIgnoreSource(nameof(LectureEntity.User))]
    [MapperIgnoreTarget(nameof(LectureDetailModel.Cards))]
    [MapperIgnoreSource(nameof(LectureEntity.CardResults))]
    internal static partial LectureDetailModel MapToDetailModelInternal(this LectureEntity entity);

    public static LectureDetailModel MapToDetailModel(this LectureEntity entity)
    {
        var model = entity.MapToDetailModelInternal();

        var cards = entity.CardCollection?.Cards;
        model.Cards = cards?.MapToDetailModel() ?? [];

        return model;
    }

    [MapperIgnoreTarget(nameof(LectureEntity.Id))]
    [MapperIgnoreTarget(nameof(LectureEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(LectureEntity.User))]
    [MapperIgnoreTarget(nameof(LectureEntity.CardResults))]
    public static partial LectureEntity MapToEntity(this LectureCreateModel model);
}