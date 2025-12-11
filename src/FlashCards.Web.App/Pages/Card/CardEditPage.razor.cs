using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Pages.Card
{
    public class CardEditPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }
        [Parameter] public Guid CardId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
        [Inject] protected CardFacade CardFacade { get; set; } = null!;

        protected CardUpdateModel? Card { get; set; }

        protected string? ErrorMessage { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var detail = await CardFacade.GetByIdAsync(CardId);

                if (detail is null)
                {
                    NavigationManager.NavigateTo($"/collections/{CollectionId}/cards");
                    return;
                }

                Card = new CardUpdateModel
                {
                    Id = detail.Id,
                    QuestionType = detail.QuestionType,
                    QuestionText = detail.QuestionText,
                    QuestionImageUrl = detail.QuestionImageUrl,
                    AnswerType = detail.AnswerType,
                    CorrectAnswerText = detail.CorrectAnswerText,
                    Description = detail.Description,
                    CardCollectionId = detail.CardCollectionId,
                };
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load collection: {ex.Message}";
            }

        }

        protected async Task HandleSubmit(CardUpdateModel updatedCard)
        {
            if (Card is null)
                return;

            try
            {
                await CardFacade.UpdateAsync(updatedCard.Id, updatedCard);

                NavigationManager.NavigateTo($"/collections/{CollectionId}/cards");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save to collection: {ex.Message}";
            }
        }

        protected void HandleCancel()
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}/cards");
        }
    }
}