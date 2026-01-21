using FlashCards.Api.BL.Facades.Interfaces;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.Models.CardResult;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.BL.Facades;

public class CardResultFacade(ICardResultRepository cardResultRepository)
    :FacadeBase<ICardResultRepository, CardResultEntity>(cardResultRepository),
        ICardResultFacade
{
    private readonly ICardResultRepository _cardResultRepository = cardResultRepository;

    public async Task<bool> ExistsAsync(Guid id)
        => await _cardResultRepository.ExistsAsync(id);

    public async Task<bool> DeleteAsync(Guid id, Guid creatorId, IList<string> userRoles)
    {
        await ThrowIfWrongOwnerAndNotAdmin(id, userRoles, creatorId);

        var exists = await _cardResultRepository.ExistsAsync(id);
        if (!exists)
            return false;

        await _cardResultRepository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> SetCardResultAsync(Guid cardResultId, bool isCorrect, Guid creatorId, IList<string> userRoles)
    {
        await ThrowIfWrongOwnerAndNotAdmin(cardResultId, userRoles, creatorId);

        if (cardResultId == Guid.Empty)
            throw new ArgumentException("Card result ID cannot be empty.", nameof(cardResultId));

        var entity = await _cardResultRepository.GetByIdAsync(cardResultId);
        if (entity is null)
            return false;

        entity.IsCorrect = isCorrect;
        await _cardResultRepository.UpdateAsync(entity);

        return isCorrect;
    }

    public async Task<CardResultDetailModel> CreateAsync(CardResultCreateModel model, Guid creatorId)
    {
        if (model.CardId == Guid.Empty)
            throw new ArgumentException("Card ID cannot be empty.", nameof(model.CardId));

        if (model.LectureId == Guid.Empty)
            throw new ArgumentException("Lecture ID cannot be empty.", nameof(model.LectureId));

        var existing = await _cardResultRepository
            .SearchQuery(r =>
                r.CardId == model.CardId &&
                r.LectureId == model.LectureId)
            .FirstOrDefaultAsync();

        if (existing != null)
        {
            existing.IsCorrect = model.IsCorrect;
            existing.AnsweredAt = model.AnsweredAt;
            
            var updatedEntity = await _cardResultRepository.UpdateAsync(existing);
            return updatedEntity.MapToDetailModel();
        }

        // Create new card result if it doesn't exist
        var createdEntity = await _cardResultRepository.InsertAsync(model.MapToEntity(creatorId));

        return createdEntity.MapToDetailModel();
    }
}