using FlashCards.Common.Objects.Models;

namespace FlashCards.Web.BL.Facades;

public class StatisticsFacade(IStatisticsApiClient apiClient)
{
    public async Task<StatisticsModel> GetUserStatisticsAsync()
    {
        return await apiClient.StatisticsGetAsync();
    }

    public async Task<StatisticsDetailModel> GetLectureStatisticsDetailAsync(Guid lectureId)
    {
        return await apiClient.StatisticsGetAsync(lectureId);
    }
}