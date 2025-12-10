using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardCollectionFacade
{
    Task<List<CardCollectionListModel>> GetAllAsync(CardCollectionFilter filter, Guid creatorId, bool tracking = false);
    Task<CardCollectionDetailModel?> GetByIdAsync(Guid id);
    Task<int> GetCountAsync(CardCollectionFilter filter, bool tracking = false);
    Task<CardCollectionDetailModel> CreateAsync(CardCollectionCreateModel model, Guid creatorId);
    Task<CardCollectionDetailModel?> UpdateAsync(CardCollectionUpdateModel model, Guid creatorId, IList<string> userRoles);
    Task<bool> DeleteAsync(Guid id, Guid creatorId, IList<string> userRoles);
    Task<bool> ExistsAsync(Guid id);
    Task<List<CardCollectionListModel>> FindByTitleAsync(string titleFragment);
    Task<List<CardCollectionListModel>> FindByCreatorNameAsync(string nameFragment);
    Task<CardCollectionDetailModel?> AddCardToCardCollection(Guid cardId, Guid cardCollectionId, Guid creatorId,
        IList<string> userRoles);
}