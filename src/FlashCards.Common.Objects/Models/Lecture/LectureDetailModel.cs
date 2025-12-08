using FlashCards.Common.Objects.Models.Card;

namespace FlashCards.Common.Objects.Models.Lecture;

public record LectureDetailModel : IWithId
{
    public Guid Id { get; set; }
    public required bool IsCompleted { get; set; }
    public required Guid UserId { get; set; }
    public IList<CardDetailModel> Cards { get; set; } = [];

}