namespace FlashCards.Common.Objects.Models.Lecture;

public record LectureUpdateModel : IWithId
{
    public required Guid Id { get; set; }
    public bool IsCompleted { get; init; }
}