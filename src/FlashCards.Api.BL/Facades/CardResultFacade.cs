using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.Models.CardResult;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class CardResultFacade(ICardResultRepository cardResultRepository) : ICardResultFacade
{

    public async Task<bool> DeleteAsync(Guid id)
    {
        var exists = await cardResultRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await cardResultRepository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> MarkCardResultAsCorrectAsync(Guid cardId, Guid userId, Guid lectureId, bool isCorrect)
    {
        var cardResultEntity = await CreateAsync(cardId, userId, lectureId, isCorrect);

        return cardResultEntity != null;
    }
    private async Task<CardResultEntity?> CreateAsync(Guid cardId, Guid userId, Guid lectureId, bool isCorrect)
    {
        if (cardId == Guid.Empty || userId == Guid.Empty || lectureId == Guid.Empty)
            return null;

        var existing = await cardResultRepository
            .SearchQuery(r =>
                r.CardId == cardId &&
                r.UserId == userId &&
                r.LectureId == lectureId)
            .FirstOrDefaultAsync();

        if (existing != null)
            return existing;

        var model = new CardResultCreateModel
        {
            CardId = cardId,
            UserId = userId,
            LectureId = lectureId,
            IsCorrect = isCorrect
        };

        var entity = model.MapToEntity();
        return await cardResultRepository.InsertAsync(entity);
    }
}