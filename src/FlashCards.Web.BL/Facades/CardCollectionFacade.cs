using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Web.BL.Facades;

public class CardCollectionFacade(ICardCollectionApiClient apiClient)
{
    public Task<ICollection<CardCollectionListModel>> GetAllAsync(
        int? page = null,
        int? pageSize = null,
        bool? ascending = null,
        IEnumerable<string>? sortFields = null,
        bool? filterAvailableCollections = null,
        DateTimeOffset? cardsStartTime = null,
        DateTimeOffset? cardsEndTime = null)
        => apiClient.CardcollectionsGetAsync(
            page,
            pageSize,
            ascending,
            sortFields,
            filterAvailableCollections,
            cardsStartTime,
            cardsEndTime);

    public Task<CardCollectionDetailModel?> GetByIdAsync(Guid id)
        => apiClient.CardcollectionsGetAsync(id);

    public Task<CardCollectionDetailModel> CreateAsync(CardCollectionCreateModel model)
        => apiClient.CardcollectionsPostAsync(model);

    public Task<CardCollectionDetailModel> UpdateAsync(CardCollectionUpdateModel model)
        => apiClient.CardcollectionsPutAsync(model);

    public Task DeleteAsync(Guid id)
        => apiClient.CardcollectionsDeleteAsync(id);

    public Task<ICollection<CardCollectionListModel>> SearchAsync(
        string? titlePart,
        string? creatorNamePart)
        => apiClient.SearchAsync(titlePart ?? string.Empty, creatorNamePart ?? string.Empty);

    public Task<CardCollectionDetailModel> AddCardToCollectionAsync(
        Guid cardId,
        Guid collectionId)
        => apiClient.AddcardtocollectionAsync(cardId, collectionId);
}