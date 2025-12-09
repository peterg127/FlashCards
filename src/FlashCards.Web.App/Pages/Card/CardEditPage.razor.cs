using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Pages.Card
{
    public class CardEditPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }
        [Parameter] public Guid CardId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

        protected CardUpdateModel? Card { get; set; }

        protected override async Task OnInitializedAsync()
        {
            // Mocking card load for now
            Card = new CardUpdateModel
            {
                Id = CardId,
                CardCollectionId = CollectionId,
                QuestionType = CardQuestionType.Text,
                QuestionText = "Example question?",
                CorrectAnswerText = "Example answer",
                Description = "Sample description",
                AnswerType = CardAnswerType.Text
            };

            await Task.CompletedTask;
        }

        protected async Task HandleSubmit(CardUpdateModel updatedCard)
        {
            // Mock "saving"
            Console.WriteLine($"Saving card: {updatedCard.QuestionText}");

            // In reality: await CardFacade.UpdateAsync(updatedCard);

            NavigationManager.NavigateTo($"/collections/{CollectionId}/cards");

            await Task.CompletedTask;
        }

        protected void HandleCancel()
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}/cards");
        }
    }
}