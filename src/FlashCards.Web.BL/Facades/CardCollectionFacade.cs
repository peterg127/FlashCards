using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL;

namespace FlashCards.Web.BL.Facades
{
    public class CardCollectionFacade
    {
        private readonly ICardCollectionClient apiClient;

        public CardCollectionFacade(ICardCollectionClient apiClient)
        {
            this.apiClient = apiClient;
        }
        public async Task<ICollection<CardCollectionListModel>> GetAllAsync(
            int? page = null,
            int? pageSize = null,
            bool? ascending = null,
            IEnumerable<string> sortFields = null,
            bool? filterAvailableCollections = null,
            DateTimeOffset? cardsStartTime = null,
            DateTimeOffset? cardsEndTime = null)
        {
            return await apiClient.CardcollectionsGetAsync(
                page,
                pageSize,
                ascending,
                sortFields,
                filterAvailableCollections,
                cardsStartTime,
                cardsEndTime
            );
        }

        public async Task<CardCollectionDetailModel> GetByIdAsync(Guid id)
        {
            return await apiClient.CardcollectionsGetAsync(id);
        }

        public async Task CreateAsync(CardCollectionCreateModel model)
        {
            await apiClient.CardcollectionsPostAsync(model);
        }

        public async Task UpdateAsync(Guid id, CardCollectionUpdateModel model)
        {
            await apiClient.CardcollectionsPutAsync(id, model);
        }

        public async Task DeleteAsync(Guid id)
        {
            await apiClient.CardcollectionsDeleteAsync(id);
        }
    }
}