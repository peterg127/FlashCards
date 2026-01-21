using FlashCards.Common.Objects.Models.CardResult;

namespace FlashCards.Web.BL.Facades
{
    public class CardResultFacade(ICardResultApiClient apiClient)
    {
        public async Task<CardResultDetailModel> CreateAsync(CardResultCreateModel model)
        {
            return await apiClient.CardresultsPostAsync(model);
        }
    }
}