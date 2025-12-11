using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.User;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.BL.Mappers;

[Mapper]
public static partial class CardCollectionMapper
{
    // Get list
    public static IQueryable<CardCollectionListModel> ProjectToListModel(
        this IQueryable<CardCollectionEntity> query, Guid currentUserId)
    {
        return query.Select(c => new CardCollectionListModel
        {
            Id = c.Id,
            Title = c.Title,
            CardsStartTime = c.CardsStartTime,
            CardsEndTime = c.CardsEndTime,
            CreatorId = c.CreatorId,
            Creator = c.Creator != null ? MapToCreatorModel(c.Creator) : null,
            IsCompleted = c.Lectures.Any(l => l.CreatorId == currentUserId && l.IsCompleted)
        });
    }

    [MapperIgnoreSource(nameof(UserEntity.Role))]
    [MapperIgnoreSource(nameof(UserEntity.AttendedLectures))]
    [MapperIgnoreSource(nameof(UserEntity.CreatedCollections))]
    [MapperIgnoreSource(nameof(UserEntity.CreatorId))]
    private static partial CreatorModel MapToCreatorModel(UserEntity entity);

    // Get detail

    [MapperIgnoreSource(nameof(CardCollectionEntity.Creator))]
    [MapperIgnoreTarget(nameof(CardCollectionDetailModel.Creator))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreTarget(nameof(CardCollectionDetailModel.Cards))]
    [MapperIgnoreSource(nameof(CardCollectionEntity.Lectures))]
    internal static partial CardCollectionDetailModel MapToDetailModelInternal(this CardCollectionEntity entity);

    public static CardCollectionDetailModel MapToDetailModel(this CardCollectionEntity entity)
    {
        var model = entity.MapToDetailModelInternal();
        
        model.Creator = entity.Creator is null ? null : MapToCreatorModel(entity.Creator);
        model.Cards = entity.Cards
            .AsQueryable()
            .ProjectToListModel()
            .ToList();

        return model;
    }

    // POST create
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Id))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Creator))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Lectures))]
    public static partial CardCollectionEntity MapToEntity(this CardCollectionCreateModel model, Guid creatorId);

    // PUT update
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Creator))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Cards))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.Lectures))]
    [MapperIgnoreTarget(nameof(CardCollectionEntity.CreatorId))]
    public static partial void MapToEntity(this CardCollectionUpdateModel model, CardCollectionEntity target);
}