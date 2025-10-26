using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Api.BL.Facades;

public interface ICardFacade
{
    //Task<List<CardListModel>> GetAllAsync(CardFilter? filter = null);

    Task<CardDetailModel?> GetByIdAsync(Guid id);

    Task<CardDetailModel> CreateAsync(CardCreateModel model);

    Task<CardDetailModel?> UpdateAsync(CardUpdateModel model);

    Task<bool> DeleteAsync(Guid id);
}