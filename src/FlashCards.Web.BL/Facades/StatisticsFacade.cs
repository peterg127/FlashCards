using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;

namespace FlashCards.Web.BL.Facades;

public class StatisticsFacade(IStatisticsApiClient apiClient)
{
    public async Task<StatisticsModel> GetUserStatisticsAsync(
        int page = 1,
        int pageSize = 10,
        bool ascending = true,
        IEnumerable<string>? sortFields = null,
        bool? isCompleted = null,
        DateTimeOffset? startedAtFrom = null,
        DateTimeOffset? startedAtTo = null,
        string? cardCollectionTitle = null)
    {
        return await apiClient.StatisticsGetAsync(
            page,
            pageSize,
            ascending,
            sortFields,
            isCompleted,
            startedAtFrom,
            startedAtTo,
            cardCollectionTitle);
    }

    public async Task<StatisticsDetailModel> GetLectureStatisticsDetailAsync(Guid lectureId)
    {
        return await apiClient.StatisticsGetAsync(lectureId);
    }
}