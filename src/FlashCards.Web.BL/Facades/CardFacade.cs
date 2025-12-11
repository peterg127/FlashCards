using FlashCards.Common.Objects.Models.Card;

namespace FlashCards.Web.BL.Facades
{
    public class CardFacade(ICardApiClient apiClient)
    {
        public async Task<ICollection<CardListModel>> GetAllAsync(int? page = null, int? pageSize = null)
        {
            return await apiClient.CardsGetAsync(page, pageSize);
        }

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
            await apiClient.CardsPutAsync(id, model);
        }

        public async Task DeleteAsync(Guid id)
        {
            await apiClient.CardsDeleteAsync(id);
        }
    }
}