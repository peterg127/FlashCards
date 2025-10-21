using FlashCards.Common.Enums;

namespace FlashCards.Common.Objects.Models.Card;

public record CardListModel : IWithId
{
    public required Guid Id { get; set; }
    public CardQuestionType QuestionType { get; set; }
    public string? QuestionText { get; set; }
    public CardAnswerType AnswerType { get; set; }
    //public Guid CardCollectionId { get; set; }
}