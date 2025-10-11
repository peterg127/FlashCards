using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Entities;

public record Card : IEntity
{
    public Guid Id { get; set; }
}