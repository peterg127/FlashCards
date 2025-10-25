using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.CardResult;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;

[Mapper]
public static partial class CardResultMapper
{
    // Get detail

    [MapperIgnoreSource(nameof(CardResultEntity.Card))]
    [MapperIgnoreSource(nameof(CardResultEntity.CardId))]
    [MapperIgnoreSource(nameof(CardResultEntity.User))]
    [MapperIgnoreSource(nameof(CardResultEntity.UserId))]
    [MapperIgnoreSource(nameof(CardResultEntity.Lecture))]
    [MapperIgnoreSource(nameof(CardResultEntity.LectureId))]
    [MapperIgnoreTarget(nameof(CardResultDetailModel.IsCorrect))]
    public static partial CardResultDetailModel MapToReDetailModel(this CardResultEntity entity);

    public static partial IList<CardResultDetailModel> MapToDetailModel(this IEnumerable<CardResultEntity> entities);

}