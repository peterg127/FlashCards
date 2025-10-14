using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Entities;
public record LectureEntity : IEntity
{
    public Guid Id { get; set; }
    public required bool IsCompleted { get; set; }
    public required Guid CardCollectionId { get; set; }
    public CardCollectionEntity? CardCollection { get; init; }
    public required Guid UserId { get; set; }
    public UserEntity? User { get; init; }
    public ICollection<CardResultEntity> CardResults { get; init; } = [];
}
