using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Api.BL.Facades;

public interface ICardCollectionFacade
{
    Task<List<CardCollectionListModel>> GetAllAsync(CardCollectionFilter filter);


    Task<CardCollectionDetailModel?> GetByIdAsync(Guid id);

    Task<CardCollectionListModel> CreateAsync(CardCollectionCreateModel model);

    Task<CardCollectionListModel?> UpdateAsync(CardCollectionUpdateModel model);

    Task<bool> DeleteAsync(Guid id);
}