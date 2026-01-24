using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;

namespace FlashCards.Web.BL.Facades;

public class CardFacade(ICardApiClient apiClient)
{
    public Task<ICollection<CardListModel>> GetAllAsync(
        int? page = null,
        int? pageSize = null,
        bool? ascending = null,
        IEnumerable<string>? sortFields = null,
        string? questionTitle = null,
        string? description = null,
        Guid? cardCollectionId = null)
        => apiClient.CardsGetAsync(
            page,
            pageSize,
            ascending,
            sortFields,
            questionTitle,
            description,
            cardCollectionId);

    public async Task<CardDetailModel> GetByIdAsync(Guid id)
    {
        return await apiClient.CardsGetAsync(id);
    }

    public async Task CreateAsync(CardCreateModel model)
    {
        await apiClient.CardsPostAsync(model);
    }

    public async Task UpdateAsync(Guid id, CardUpdateModel model)
    {
        await apiClient.CardsPutAsync(model);
    }

    public async Task DeleteAsync(Guid id)
    {
        await apiClient.CardsDeleteAsync(id);
    }
}