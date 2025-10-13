using FlashCards.Api.DAL.Entities.Interfaces;

namespace FlashCards.Api.DAL.Entities;

public record CardResultEntity : IEntity
{
    public Guid Id { get; set; }
    public required Guid CardId { get; set; }
    public CardEntity? Card { get; init; }
    public required Guid UserId { get; set; }
    public UserEntity? User { get; init; }
    public required Guid UserLessonResultId { get; set; }
    public UserLessonResultsEntity? UserLessonResult { get; init; }
    public bool IsCorrect { get; set; }
    public DateTime AnsweredAt { get; set; }


}