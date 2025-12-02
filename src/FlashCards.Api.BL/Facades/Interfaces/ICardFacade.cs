using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardFacade
{
    Task<List<CardListModel>> GetAllAsync(CardFilter filter, bool tracking = false);
    Task<CardDetailModel?> GetByIdAsync(Guid id, bool tracking = false);
    Task<int> GetCountAsync(CardFilter filter, bool tracking = false);
    Task<CardDetailModel> CreateAsync(CardCreateModel model);
    Task<CardDetailModel?> UpdateAsync(CardUpdateModel model);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}