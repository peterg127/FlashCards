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
    [MapperIgnoreSource(nameof(CardEntity.CreatorId))]
    private static partial CardListModel MapList(CardEntity entity);

    // Used for lectures, no card results needed here yet
    public static partial IQueryable<CardDetailModel> ProjectToDetailModel(this IQueryable<CardEntity> query);

    [MapperIgnoreSource(nameof(CardEntity.CardCollection))]
    [MapperIgnoreSource(nameof(CardEntity.CardResults))]
    [MapperIgnoreTarget(nameof(CardDetailModel.CardResults))]
    [MapperIgnoreSource(nameof(CardEntity.CreatorId))]
    private static partial CardDetailModel MapDetail(CardEntity entity);

    // Get detail

    [MapperIgnoreSource(nameof(CardEntity.CardCollection))]
    [MapperIgnoreSource(nameof(CardEntity.CardResults))]
    [MapperIgnoreTarget(nameof(CardDetailModel.CardResults))]
    [MapperIgnoreSource(nameof(CardEntity.CreatorId))]
    internal static partial CardDetailModel MapToDetailModelInternal(this CardEntity entity);

    [UserMapping(Default = true)]
    public static CardDetailModel MapToDetailModel(this CardEntity entity)
    {
        var model = entity.MapToDetailModelInternal();

        model.CardResults = entity.CardResults
            .MapToDetailModel();

        return model;
    }

    // POST create
    [MapperIgnoreTarget(nameof(CardEntity.Id))]
    [MapperIgnoreTarget(nameof(CardEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(CardEntity.CardResults))]
    public static partial CardEntity MapToEntity(this CardCreateModel model, Guid creatorId);

    // PUT update: map onto existing entity instance
    [MapperIgnoreTarget(nameof(CardEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(CardEntity.CardResults))]
    [MapperIgnoreTarget(nameof(CardEntity.CreatorId))]
    public static partial void MapToEntity(this CardUpdateModel model, CardEntity target);
}