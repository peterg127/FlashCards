using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers.Interfaces;
using Riok.Mapperly.Abstractions;

namespace FlashCards.Api.DAL.Mappers;

[Mapper]
public partial class CardEntityMapper : IEntityMapper<CardEntity>
{
    [MapperIgnoreTarget(nameof(CardEntity.Id))]
    [MapperIgnoreSource(nameof(CardEntity.Id))]
    [MapperIgnoreTarget(nameof(CardEntity.CardResult))]
    [MapperIgnoreSource(nameof(CardEntity.CardResult))]
    [MapperIgnoreTarget(nameof(CardEntity.CardCollection))]
    [MapperIgnoreSource(nameof(CardEntity.CardCollection))]
    public partial void MapToExistingEntity(CardEntity source, CardEntity target);
}