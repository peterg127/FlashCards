using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Common.Objects.Models.Shared;

namespace FlashCards.Common.Objects.Models;

public record StatisticsDetailModel : IWithId
{
    public Guid Id { get; set; }
    public required Guid UserId { get; set; }
    public required Guid LectureId { get; set; }
    public int TotalLecturesCount { get; set; }
    public int TotalCardsReviewedCount { get; set; }
    public double? AverageLectureDurationSeconds { get; set; }
    public LectureDetailModel? Lecture { get; set; }
}