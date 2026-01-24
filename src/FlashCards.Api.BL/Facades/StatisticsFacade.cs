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
    public async Task<StatisticsModel> GetUserStatisticsAsync(Guid userId, LectureFilter? filter = null)
    {
        filter ??= new LectureFilter();

        // Get all lectures for the user for aggregate calculations
        var allLecturesFilter = new LectureFilter();
        var allLectures = await lectureRepository.GetLecturesFilteredQuery(allLecturesFilter, tracking: false)
            .Where(l => l.CreatorId == userId)
            .ToListAsync();

        var lectureIds = allLectures.Select(l => l.Id).ToList();

        // Get all card results for aggregates
        var cardResultFilter = new CardResultFilter();
        var allCardResults = lectureIds.Any()
            ? await cardResultRepository.GetCardResultsFilteredQuery(cardResultFilter, tracking: false)
                .Where(c => lectureIds.Contains(c.LectureId))
                .ToListAsync()
            : [];

        // Get filtered and paginated lectures
        var filteredQuery = lectureRepository.GetLecturesFilteredQuery(filter, tracking: false)
            .Where(l => l.CreatorId == userId);

        var totalCount = await filteredQuery.CountAsync();

        var lectures = await filteredQuery
            .ApplyPagination(filter)
            .ToListAsync();

        // Build lecture list models
        var lectureListModels = lectures
            .Select(l => new LectureListModel
            {
                Id = l.Id,
                CardCollectionId = l.CardCollectionId,
                IsCompleted = l.IsCompleted,
                StartedAt = l.StartedAt,
                EndedAt = l.EndedAt,
                DurationSeconds = l.DurationSeconds
            })
            .ToList();

        // Create paged result for lectures
        var lecturesPagedResult = new PagedResult<LectureListModel>
        {
            Items = lectureListModels,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };

        return new StatisticsModel
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TotalLecturesCount = allLectures.Count,
            TotalCardsReviewedCount = allCardResults.Count,
            AverageLectureDurationSeconds = allLectures
                .Where(l => l.DurationSeconds.HasValue)
                .Average(l => l.DurationSeconds),
            Lectures = lecturesPagedResult
        };
    }

    public async Task<StatisticsDetailModel> GetLectureStatisticsDetailAsync(Guid lectureId, Guid userId)
    {
        if (lectureId == Guid.Empty)
            throw new ArgumentException("Lecture ID cannot be empty.", nameof(lectureId));

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        // Get the specific lecture
        var lecture = await lectureRepository.GetByIdAsync(lectureId);
        if (lecture is null)
            throw new KeyNotFoundException("Lecture not found.");

        // Verify ownership
        if (lecture.CreatorId != userId)
            throw new UnauthorizedAccessException("You do not have permission to view this lecture's statistics.");

        // Get all lectures for user to calculate aggregates
        var lectureFilter = new LectureFilter();
        var allLectures = await lectureRepository.GetLecturesFilteredQuery(lectureFilter, tracking: false)
            .Where(l => l.CreatorId == userId)
            .ToListAsync();

        var lectureIds = allLectures.Select(l => l.Id).ToList();

        // Get all card results for those lectures
        var cardResultFilter = new CardResultFilter();
        var allCardResults = lectureIds.Any()
            ? await cardResultRepository.GetCardResultsFilteredQuery(cardResultFilter, tracking: false)
                .Where(c => lectureIds.Contains(c.LectureId))
                .ToListAsync()
            : [];

        // Get card results for the specific lecture
        var lectureCardResults = allCardResults.Where(cr => cr.LectureId == lectureId).ToList();

        // Build lecture detail model with cards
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
            var cardResultsForCard = lectureCardResults
                .Where(cr => cr.CardId == card.Id)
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

        return new StatisticsDetailModel
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            LectureId = lectureId,
            TotalLecturesCount = allLectures.Count,
            TotalCardsReviewedCount = allCardResults.Count,
            AverageLectureDurationSeconds = allLectures
                .Where(l => l.DurationSeconds.HasValue)
                .Average(l => l.DurationSeconds),
            Lecture = lectureDetailModel
        };
    }
}