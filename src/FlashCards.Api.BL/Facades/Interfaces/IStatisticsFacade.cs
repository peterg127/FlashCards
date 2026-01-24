using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface IStatisticsFacade
{
    Task<StatisticsModel> GetUserStatisticsAsync(Guid userId, LectureFilter? filter = null);
    Task<StatisticsDetailModel> GetLectureStatisticsDetailAsync(Guid lectureId, Guid userId);
}