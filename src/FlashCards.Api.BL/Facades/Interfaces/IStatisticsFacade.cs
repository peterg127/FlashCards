using FlashCards.Common.Objects.Models;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface IStatisticsFacade
{
    Task<StatisticsModel> GetUserStatisticsAsync(Guid userId);
}