using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Entities;

public record CardCollectionEntity : IEntity
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required DateTime CardsAvailableFrom { get; set; }
    public required DateTime CardsAvailableUntil { get; set; }
    public  string? Description { get; set; }
    public required Guid CreatorId { get; set; }
    public UserEntity? Creator { get; set; }
    public ICollection<CardEntity> Cards { get; init; } = [];
    public ICollection<LectureEntity> Lectures { get; init; } = [];
}
