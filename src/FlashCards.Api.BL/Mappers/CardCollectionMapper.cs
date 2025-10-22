using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.CardCollection;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;

[Mapper]
public partial class CardCollectionMapper
{
    [MapperIgnoreSource(nameof(CardCollectionEntity.Description))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Lectures))]
    public partial CardCollectionListModel ToListModel(CardCollectionEntity entity);

    
    public partial List<CardCollectionListModel> ToListModels(IEnumerable<CardCollectionEntity> entities);

    public partial CardCollectionDetailModel ToDetailModel(CardCollectionEntity entity);


    [MapperIgnoreTarget(nameof(CardCollectionEntity.Id))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Creator))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Lectures))]
    public partial CardCollectionEntity ToEntity(CardCollectionCreateModel model);

    [MapperIgnoreTarget(nameof(CardCollectionEntity.Creator))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Lectures))]
    public partial void UpdateEntity(CardCollectionUpdateModel model, CardCollectionEntity entity);
}