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

public class LectureFacade(ILectureRepository lectureRepository, ICardRepository cardRepository)
    : FacadeBase<ILectureRepository, DAL.Entities.LectureEntity>(lectureRepository),
        ILectureFacade
{
    private readonly ILectureRepository _lectureRepository = lectureRepository;

    public async Task<LectureDetailModel> StartLecture(Guid cardCollectionId, Guid creatorId)
    {
        var lectureModel = await CreateAsync(cardCollectionId, creatorId);

        var filter = new CardFilter();

        var cardsPage = await GetLectureCardsPageAsync(lectureModel.Id, filter);

        lectureModel.CardsPage= cardsPage;

        return lectureModel; 
    }

    public async Task<LectureDetailModel> EndLecture(Guid lectureId, Guid creatorId, IList<string> userRoles)
    {
        await ThrowIfWrongOwnerAndNotAdmin(lectureId, userRoles, creatorId);

        if (lectureId == Guid.Empty)
            throw new ArgumentException("Lecture ID cannot be empty.", nameof(lectureId));

        var lecture = await _lectureRepository.GetByIdAsync(lectureId);
        if (lecture is null)
            throw new KeyNotFoundException("Lecture not found.");

        lecture.EndedAt = DateTimeOffset.UtcNow;

        lecture.IsCompleted = true;
        lecture.DurationSeconds = (lecture.EndedAt - lecture.StartedAt)?.TotalSeconds;
        
        var updatedLecture = await _lectureRepository.UpdateAsync(lecture);

        return updatedLecture.MapToDetailModel();
    }

    public async Task<LectureDetailModel> GetLectureById(Guid lectureId)
    {
        if (lectureId == Guid.Empty)
            throw new ArgumentException("Lecture ID cannot be empty.", nameof(lectureId));

        var lecture = await _lectureRepository.GetByIdAsync(lectureId);
        if (lecture is null)
            throw new KeyNotFoundException("Lecture not found.");

        var lectureDetailModel = lecture.MapToDetailModel();

        var filter = new CardFilter();
        var cardsPage = await GetLectureCardsPageAsync(lectureId, filter);

        lectureDetailModel.CardsPage = cardsPage;

        return lectureDetailModel;
    }

    public async Task<bool> DeleteLectureAsync(Guid lectureId, Guid userId, IList<string> userRoles)
    {
        await ThrowIfWrongOwnerAndNotAdmin(lectureId, userRoles, userId);

        if (lectureId == Guid.Empty)
            throw new ArgumentException("Lecture ID cannot be empty.", nameof(lectureId));

        var lecture = await _lectureRepository.GetByIdAsync(lectureId);
        if (lecture is null)
            return false;

        await _lectureRepository.DeleteAsync(lectureId);
        return true;
    }

    private async Task<PagedResult<CardDetailModel>> GetLectureCardsPageAsync(Guid lectureId, CardFilter cardFilter, bool tracking = false)
    {
        var lecture = await _lectureRepository.GetByIdAsync(lectureId);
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
    
    private async Task<LectureDetailModel> CreateAsync(Guid cardCollectionId, Guid creatorId)
    {
        if (cardCollectionId == Guid.Empty)
            throw new ArgumentException("Card collection ID cannot be empty.", nameof(cardCollectionId));

        if (creatorId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(creatorId));

        var model = new LectureCreateModel
        {
            CardCollectionId = cardCollectionId,
            IsCompleted = false,
            StartedAt = DateTimeOffset.UtcNow
        };

        var createdEntity = await _lectureRepository.InsertAsync(model.MapToEntity(creatorId));

        return createdEntity.MapToDetailModel();
    }
}