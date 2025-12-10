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
    [MapperIgnoreSource(nameof(CardResultEntity.Lecture))]
    [MapperIgnoreSource(nameof(CardResultEntity.LectureId))]
    [MapperIgnoreSource(nameof(CardResultEntity.CreatorId))]
    [MapperIgnoreTarget(nameof(CardResultDetailModel.AnswerText))]
    public static partial CardResultDetailModel MapToDetailModel(this CardResultEntity entity);

    public static partial IList<CardResultDetailModel> MapToDetailModel(this IEnumerable<CardResultEntity> entities);

    // POST create
   
    [MapperIgnoreTarget(nameof(CardResultEntity.Id))]
    [MapperIgnoreTarget(nameof(CardResultEntity.Card))]
    [MapperIgnoreTarget(nameof(CardResultEntity.Lecture))]
    public static partial CardResultEntity MapToEntity(this CardResultCreateModel model, Guid creatorId);
}