using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories.Extensions;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Common.Objects.Models.Shared;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class LectureFacade(ILectureRepository lectureRepository, ICardRepository cardRepository): ILectureFacade
{

    public async Task<LectureDetailModel> StartLecture(Guid cardCollectionId, Guid userId)
    {
        var lectureModel = await CreateAsync(cardCollectionId, userId);

        var filter = new CardFilter();

        var cardsPage = await GetLectureCardsPageAsync(lectureModel.Id, filter);

        lectureModel.CardsPage= cardsPage;

        return lectureModel; 
    }

    public async Task<LectureDetailModel> EndLecture(Guid lectureId)
    {
        if (lectureId == Guid.Empty)
            throw new ArgumentException("Lecture ID cannot be empty.", nameof(lectureId));


        var lecture = await lectureRepository.GetByIdAsync(lectureId);
        if (lecture is null)
            throw new KeyNotFoundException("Lecture not found.");

        lecture.EndedAt = DateTimeOffset.UtcNow;

        lecture.IsCompleted = true;
        lecture.DurationSeconds = (lecture.EndedAt - lecture.StartedAt)?.TotalSeconds;
        
        var updatedLecture = await lectureRepository.UpdateAsync(lecture);

        return updatedLecture.MapToDetailModel();
    }

    private async Task<PagedResult<CardDetailModel>> GetLectureCardsPageAsync(Guid lectureId, CardFilter cardFilter, bool tracking = false)
    {
        var lecture = await lectureRepository.GetByIdAsync(lectureId);
        if (lecture is null)
            throw new KeyNotFoundException("Lecture not found.");

        var cardsQuery = cardRepository
            .GetCardsFilteredQuery(cardFilter, tracking)
            .Where(c => c.CardCollectionId == lecture.CardCollectionId)
            .ProjectToDetailModel();

        var totalCount = await cardsQuery.CountAsync();

        var items = await cardsQuery
            .ApplyPagination(cardFilter)
            .ToListAsync();

        return new PagedResult<CardDetailModel>
        {
            Items = items,
            TotalCount = totalCount,
            Page = cardFilter.Page,
            PageSize = cardFilter.PageSize
        };
    }
    
    private async Task<LectureDetailModel> CreateAsync(Guid cardCollectionId, Guid userId)
    {
        if (cardCollectionId == Guid.Empty)
            throw new ArgumentException("Card collection ID cannot be empty.", nameof(cardCollectionId));

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        var model = new LectureCreateModel
        {
            CardCollectionId = cardCollectionId,
            UserId = userId,
            IsCompleted = false,
            StartedAt = DateTimeOffset.UtcNow
        };

        var createdEntity = await lectureRepository.InsertAsync(model.MapToEntity());

        return createdEntity.MapToDetailModel();
    }
}