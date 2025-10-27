using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.CardResult;

namespace FlashCards.Common.Objects.Models.Card;

public record CardDetailModel : IWithId
{
    public Guid Id { get; set; }
    public required CardQuestionType QuestionType { get; set; }
    public string? QuestionText { get; set; }
    public string? QuestionImageUrl { get; set; }
    public required CardAnswerType AnswerType { get; set; }
    public string? CorrectAnswerText { get; set; }
    public string? Description { get; set; }
    public required Guid CardCollectionId { get; set; }
    //public CardCollectionListModel? CardCollection { get; set; }
    public IList<CardResultDetailModel> CardResults { get; set; } = [];
}