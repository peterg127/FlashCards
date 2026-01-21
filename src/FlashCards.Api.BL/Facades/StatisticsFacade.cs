using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardResult;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Common.Objects.Models.Shared;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class StatisticsFacade(ILectureRepository lectureRepository, ICardRepository cardRepository, ICardResultRepository cardResultRepository) 
    : IStatisticsFacade
{
    public async Task<StatisticsModel> GetUserStatisticsAsync(Guid userId)
    {
        // Get all lectures for the user
        var lectureFilter = new LectureFilter();
        var lectures = await lectureRepository.GetLecturesFilteredQuery(lectureFilter, tracking: false)
            .Where(l => l.CreatorId == userId)
            .ToListAsync();

        var lectureIds = lectures.Select(l => l.Id).ToList();

        // Get all card results for those lectures
        var cardResultFilter = new CardResultFilter();
        var cardResults = lectureIds.Any()
            ? await cardResultRepository.GetCardResultsFilteredQuery(cardResultFilter, tracking: false)
                .Where(c => lectureIds.Contains(c.LectureId))
                .ToListAsync()
            : [];

        // Build lecture detail models with cards
        var lectureDetailModels = new List<LectureDetailModel>();
        
        foreach (var lecture in lectures)
        {
            var lectureDetailModel = lecture.MapToDetailModel();
            
            // Get cards for this lecture with card results
            var filter = new CardFilter
            {
                WithCardResult = true  
            };
            var cardsQuery = cardRepository
                .GetCardsFilteredQuery(filter, tracking: false)
                .Where(c => c.CardCollectionId == lecture.CardCollectionId)
                .ProjectToDetailModel();

            var totalCount = await cardsQuery.CountAsync();
            var items = await cardsQuery
                .ApplyPagination(filter)
                .ToListAsync();

            foreach (var card in items)
            {
                // Only get card results for THIS specific lecture
                var cardResultsForCard = cardResults
                    .Where(cr => cr.CardId == card.Id && cr.LectureId == lecture.Id)
                    .Select(cr => new CardResultDetailModel
                    {
                        Id = cr.Id,
                        AnsweredAt = cr.AnsweredAt,
                        IsCorrect = cr.IsCorrect,
                        AnswerText = cr.Card?.CorrectAnswerText
                    })
                    .ToList();
                
                card.CardResults = cardResultsForCard;
            }

            lectureDetailModel.CardsPage = new PagedResult<CardDetailModel>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };

            lectureDetailModels.Add(lectureDetailModel);
        }

        // Create paged result for lectures
        var lecturesPagedResult = new PagedResult<LectureDetailModel>
        {
            Items = lectureDetailModels,
            TotalCount = lectureDetailModels.Count,
            Page = 1,
            PageSize = lectureDetailModels.Count
        };

        return new StatisticsModel
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TotalLecturesCount = lectures.Count,
            TotalCardsReviewedCount = cardResults.Count,
            AverageLectureDurationSeconds = lectures
                .Where(l => l.DurationSeconds.HasValue)
                .Average(l => l.DurationSeconds),
            Lectures = lecturesPagedResult
        };
    }
}