using FlashCards.Common.Objects.Models;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface IStatisticsFacade
{
    Task<StatisticsModel> GetUserStatisticsAsync(Guid userId);
    Task<StatisticsDetailModel> GetLectureStatisticsDetailAsync(Guid lectureId, Guid userId);
}