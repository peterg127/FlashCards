using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.Models.CardResult;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class CardResultFacade(ICardResultRepository cardResultRepository) : ICardResultFacade
{

    public async Task<bool> ExistsAsync(Guid id)
        => await cardResultRepository.ExistsAsync(id);

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await cardResultRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await cardResultRepository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> SetCardResultAsync(Guid cardResultId, bool isCorrect)
    {
        if (cardResultId == Guid.Empty)
            throw new ArgumentException("Card result ID cannot be empty.", nameof(cardResultId));

        var entity = await cardResultRepository.GetByIdAsync(cardResultId);
        if (entity is null)
            return false;

        entity.IsCorrect = isCorrect;
        await cardResultRepository.UpdateAsync(entity);

        return isCorrect;
    }

    public async Task<CardResultDetailModel> CreateAsync(Guid cardId, Guid userId, Guid lectureId)
    {
        if (cardId == Guid.Empty)
            throw new ArgumentException("Card ID cannot be empty.", nameof(cardId));

        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));

        if (lectureId == Guid.Empty)
            throw new ArgumentException("Lecture ID cannot be empty.", nameof(lectureId));

        var existing = await cardResultRepository
            .SearchQuery(r =>
                r.CardId == cardId &&
                r.UserId == userId &&
                r.LectureId == lectureId)
            .FirstOrDefaultAsync();

        if (existing != null)
            throw new InvalidOperationException("Card result already exists.");

        var model = new CardResultCreateModel
        {
            CardId = cardId,
            UserId = userId,
            LectureId = lectureId,
            IsCorrect = false
        };

        var createdEntity =  await cardResultRepository.InsertAsync(model.MapToEntity());

        return createdEntity.MapToDetailModel();
    }
}