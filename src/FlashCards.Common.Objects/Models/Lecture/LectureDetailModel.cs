using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.Shared;

namespace FlashCards.Common.Objects.Models.Lecture;

public record LectureDetailModel : IWithId
{
    public Guid Id { get; set; }
    public required Guid CardCollectionId { get; set; }
    public required bool IsCompleted { get; set; }
    public required Guid UserId { get; set; }
    public required DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
    public double? DurationSeconds { get; set; }
    public PagedResult<CardDetailModel>? CardsPage { get; set; }
}