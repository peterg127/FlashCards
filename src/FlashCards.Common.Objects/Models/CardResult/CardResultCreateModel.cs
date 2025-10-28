namespace FlashCards.Common.Objects.Models.CardResult;

public record CardResultCreateModel
{
    public required Guid CardId { get; set; }
    public required Guid UserId { get; set; }
    public required Guid LectureId { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
    public required bool IsCorrect { get; set; }
}