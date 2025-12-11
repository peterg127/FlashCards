using System.Threading.Tasks;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Pages.Card
{
    public class CardManagementPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
        [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
        [Inject] protected CardFacade CardFacade { get; set; } = null!;

        protected CardCollectionDetailModel? Collection { get; set; }
        protected CardCreateModel NewCard { get; set; } = new CardCreateModel
        {
            QuestionType = CardQuestionType.Text,
            QuestionText = string.Empty,
            QuestionImageUrl = string.Empty,
            AnswerType = CardAnswerType.Text,
            CorrectAnswerText = string.Empty,
            CardCollectionId = Guid.Empty
        };

        protected override async Task OnInitializedAsync()
        {
            Collection = await CardCollectionFacade.GetByIdAsync(CollectionId);
        }

        protected void GoBack() => NavigationManager.NavigateTo($"/collections/{CollectionId}");

        protected async Task AddCard(CardCreateModel card)
        {
            card = card with { CardCollectionId = CollectionId };

            await CardFacade.CreateAsync(card);
        }

        protected async Task DeleteCard(Guid cardId)
        {
            await CardFacade.DeleteAsync(cardId);
        }

        protected void EditCard(Guid cardId)
        {
            NavigationManager.NavigateTo(
                $"/collections/{CollectionId}/cards/{cardId}/edit"
            );
        }
    }
}
