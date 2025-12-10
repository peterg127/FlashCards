using FlashCards.Api.DAL.Entities.Interfaces;
using FlashCards.Common.Enums;

namespace FlashCards.Api.DAL.Entities;

public record CardEntity : IEntity
{
    public Guid Id { get; set; }
    public required CardQuestionType QuestionType { get; set; }
    public string? QuestionText { get; set; }
    public string? QuestionImageUrl { get; set; }
    public required CardAnswerType AnswerType { get; set; }
    public string? CorrectAnswerText { get; set; }
    public string? Description { get; set; }
    public required Guid CardCollectionId { get; set; }
    public CardCollectionEntity? CardCollection { get; init; }
    public ICollection<CardResultEntity> CardResults { get; init; } = [];
    public required Guid CreatorId { get; set; }
}