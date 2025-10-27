using FlashCards.Common.Objects.Models.CardResult;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardResultFacade
{
    Task<bool> DeleteAsync(Guid id);
    Task<bool> MarkCardResultAsCorrectAsync(Guid cardId, Guid userId, Guid lectureId, bool isCorrect);
}