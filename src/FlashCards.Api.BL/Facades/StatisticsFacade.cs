using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class StatisticsFacade(ILectureRepository lectureRepository, ICardResultRepository cardResultRepository) 
    : IStatisticsFacade
{
    public async Task<StatisticsModel> GetUserStatisticsAsync(Guid userId)
    {
        var lectureFilter = new LectureFilter();

        var lectures = await lectureRepository.GetLecturesFilteredQuery(lectureFilter, tracking: false)
            .Where(l => l.CreatorId == userId)
            .ToListAsync();

        var lectureIds = lectures.Select(l => l.Id).ToList();

        var cardResultFilter = new CardResultFilter();

        var cardResults = lectureIds.Any()
            ? await cardResultRepository.GetCardResultsFilteredQuery(cardResultFilter, tracking: false)
                .Where(c => lectureIds.Contains(c.LectureId))
                .ToListAsync()
            : [];


        return new StatisticsModel
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TotalLecturesCount = lectures.Count,
            TotalCardsReviewedCount = cardResults.Count,
            AverageLectureDurationSeconds = lectures
                .Where(l => l.DurationSeconds.HasValue)
                .Average(l => l.DurationSeconds),
            Lectures = null
        };
    }
}