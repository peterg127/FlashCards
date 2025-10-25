namespace FlashCards.Common.Objects.Models.CardResult;

public record CardResultUpdateModel : IWithId
{
    public required Guid Id { get; set; }
    public required Guid LectureId { get; set; }
    public DateTime? AnsweredAt { get; set; }
}