using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.Card;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;
[Mapper]
public partial class CardMapper
{
    [MapperIgnoreSource(nameof(CardEntity.CorrectAnswerText))]
    [MapperIgnoreSource(nameof(CardEntity.Description))]
    [MapperIgnoreSource(nameof(CardEntity.QuestionImageUrl))]
    [MapperIgnoreSource(nameof(CardEntity.CardResults))]
    [MapperIgnoreSource(nameof(CardEntity.CardCollection))]
    [MapperIgnoreSource(nameof(CardEntity.CardCollectionId))]
    public partial CardListModel ToListModel(CardEntity entity);
    public partial List<CardListModel> ToListModels(IEnumerable<CardEntity> entities);

    public partial CardDetailModel ToDetailModel(CardEntity entity);

    [MapperIgnoreTarget(nameof(CardEntity.Id))]
    [MapperIgnoreTarget(nameof(CardEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(CardEntity.CardResults))]
    public partial CardEntity ToEntity(CardCreateModel model);

    [MapperIgnoreTarget(nameof(CardEntity.Id))]
    [MapperIgnoreTarget(nameof(CardEntity.CardCollection))]
    [MapperIgnoreTarget(nameof(CardEntity.CardResults))]
    public partial void UpdateEntity(CardUpdateModel model, CardEntity entity);

}