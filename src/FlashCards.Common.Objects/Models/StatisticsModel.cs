using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Common.Objects.Models.Shared;

namespace FlashCards.Common.Objects.Models;

public record StatisticsModel : IWithId
{
    public Guid Id { get; set; }
    public required Guid UserId { get; set; }
    public int TotalLecturesCount { get; set; }
    public int TotalCardsReviewedCount { get; set; }
    public double? AverageLectureDurationSeconds { get; set; }
    public PagedResult<LectureDetailModel>? Lectures { get; set; }
}