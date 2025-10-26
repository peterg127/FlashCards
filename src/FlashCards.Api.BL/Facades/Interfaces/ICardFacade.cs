using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardFacade
{
    IQueryable<CardListModel> GetQuery(CardFilter filter, bool tracking = false);
    Task<CardListModel?> GetByIdAsync(Guid id, bool tracking = false);
    Task<int> GetCountAsync(CardFilter filter, bool tracking = false);
    Task<CardDetailModel> CreateAsync(CardCreateModel model);
    Task<CardDetailModel?> UpdateAsync(CardUpdateModel model);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}