using System.Numerics;
using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Entities;

public record UserLessonResultsEntity : IEntity
{
    public Guid Id { get; set; }
    public required int TotalCollectionsCompleted { get; set; }
    public required int TotalAnswersCorrect { get; set; }
    public required Guid UserId { get; set; }
    public UserEntity? User { get; init; }
    public required Guid CardCollectionId { get; set; }
    public CardCollectionEntity? CardCollection { get; init; }
    public ICollection<CardResultEntity> CardResults { get; init; } = [];
}