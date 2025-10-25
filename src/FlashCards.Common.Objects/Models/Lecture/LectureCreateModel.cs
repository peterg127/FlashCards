namespace FlashCards.Common.Objects.Models.Lecture;

public record LectureCreateModel
{
    public required Guid CardCollectionId { get; set; }
    public required Guid UserId { get; set; }
}