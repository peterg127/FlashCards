using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Api.BL.Facades.Interfaces;

public interface ICardCollectionFacade
{
    IQueryable<CardCollectionListModel> GetQuery(CardCollectionFilter filter, Guid userId, bool tracking = false);
    Task<CardCollectionListModel?> GetByIdAsync(Guid id, Guid userId, bool tracking = false);
    Task<int> GetCountAsync(CardCollectionFilter filter, bool tracking = false);
    Task<CardCollectionDetailModel> CreateAsync(CardCollectionCreateModel model);
    Task<CardCollectionDetailModel?> UpdateAsync(CardCollectionUpdateModel model);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<List<CardCollectionListModel>> FindByTitleAsync(string titleFragment);
    Task<List<CardCollectionListModel>> FindByCreatorNameAsync(string nameFragment);
}