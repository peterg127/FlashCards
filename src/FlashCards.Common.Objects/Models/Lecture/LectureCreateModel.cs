namespace FlashCards.Common.Objects.Models.Lecture;

public record LectureCreateModel
{
    public required bool IsCompleted { get; set; }
    public required Guid CardCollectionId { get; set; }
    public required Guid UserId { get; set; }
    public required DateTimeOffset StartedAt { get; set; }
}