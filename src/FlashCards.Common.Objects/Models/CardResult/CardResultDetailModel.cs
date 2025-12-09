namespace FlashCards.Common.Objects.Models.CardResult;

public record CardResultDetailModel : IWithId
{
    public required Guid Id { get; set; }
    public DateTime AnsweredAt { get; set; }
    public bool? IsCorrect { get; set; }
    public string? AnswerText { get; set; }
}