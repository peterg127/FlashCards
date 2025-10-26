using FlashCards.Common.Objects.Models.CardResult;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardResultFacade
{
    Task<bool> CreateAsync(CardResultCreateModel model);
    Task<bool> DeleteAsync(Guid id);
}