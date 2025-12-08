using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.Card;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;
[Mapper]
public static partial class CardMapper 
{
    // Get list
    public static partial IQueryable<CardListModel> ProjectToListModel(this IQueryable<CardEntity> query);

    [MapperIgnoreSource(nameof(CardEntity.QuestionImageUrl))]
    [MapperIgnoreSource(nameof(CardEntity.CorrectAnswerText))]
    [MapperIgnoreSource(nameof(CardEntity.Description))]
    [MapperIgnoreSource(nameof(CardEntity.CardCollectionId))]
    [MapperIgnoreSource(nameof(CardEntity.CardCollection))]
    [MapperIgnoreSource(nameof(CardEntity.CardResults))]
    private static partial CardListModel Map(CardEntity entity);

    // Get detail

    [MapperIgnoreSource(nameof(CardEntity.CardCollection))]
    [MapperIgnoreSource(nameof(CardEntity.CardResults))]
    [MapperIgnoreTarget(nameof(CardDetailModel.CardResults))]
    internal static partial CardDetailModel MapToDetailModelInternal(this CardEntity entity);

    [UserMapping(Default = true)]
    public static CardDetailModel MapToDetailModel(this CardEntity entity)
    {
        var model = entity.MapToDetailModelInternal();

        model.CardResults = entity.CardResults
            .MapToDetailModel();

        return model;
    }

    public static partial IList<CardDetailModel> MapToDetailModel(this IEnumerable<CardEntity> entities);
 

    // POST create
    [MapperIgnoreTarget(nameof(CardEntity.Id))]
    [MapperIgnoreTarget(nameof(CardEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(CardEntity.CardResults))]
    public static partial CardEntity MapToEntity(this CardCreateModel model);

    // PUT update
    [MapperIgnoreTarget(nameof(CardEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(CardEntity.CardResults))]
    public static partial CardEntity MapToEntity(this CardUpdateModel model);
}