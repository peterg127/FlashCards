using FlashCards.Common.Objects.Models.CardResult;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardResultFacade
{
    Task<bool> ExistsAsync(Guid id);
    Task<bool> DeleteAsync(Guid id, Guid creatorId, IList<string> userRoles);
    Task<bool> SetCardResultAsync(Guid cardResultId, bool isCorrect, Guid creatorId, IList<string> userRoles);
    Task<CardResultDetailModel> CreateAsync(CardResultCreateModel model, Guid creatorId);
}