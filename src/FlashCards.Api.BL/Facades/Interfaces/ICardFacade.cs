using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardFacade
{
    Task<List<CardListModel>> GetAllAsync(CardFilter filter, bool tracking = false);
    Task<CardDetailModel?> GetByIdAsync(Guid id, bool tracking = false);
    Task<int> GetCountAsync(CardFilter filter, bool tracking = false);
    Task<CardDetailModel> CreateAsync(CardCreateModel model, Guid creatorId, IList<string> userRoles);
    Task<CardDetailModel?> UpdateAsync(CardUpdateModel model, Guid creatorId, IList<string> userRoles);
    Task<bool> DeleteAsync(Guid id, Guid creatorId, IList<string> userRoles);
    Task<bool> ExistsAsync(Guid id);
}