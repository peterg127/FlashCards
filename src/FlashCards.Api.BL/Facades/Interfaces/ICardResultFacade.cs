using FlashCards.Common.Objects.Models.CardResult;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardResultFacade
{
    Task<bool> ExistsAsync(Guid id);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> SetCardResultAsync(Guid cardResultId, bool isCorrect);
    Task<CardResultDetailModel> CreateAsync(Guid cardId, Guid userId, Guid lectureId);
}