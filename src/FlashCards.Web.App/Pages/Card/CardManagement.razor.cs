using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Pages.Card
{
    public class CardManagementPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

        protected CardCollectionDetailModel Collection { get; set; } = new()
        {
            Id = Guid.NewGuid(),
            Title = "Demo Collection",
            Description = "This is a mocked collection for testing UI",
            CreatorId = Guid.NewGuid(),
            CardsStartTime = DateTime.UtcNow,
            CardsEndTime = DateTime.UtcNow.AddDays(30)
        };

        protected List<CardCreateModel> Cards { get; set; } = new();

        protected CardCreateModel NewCard { get; set; } = new CardCreateModel
        {
            QuestionType = CardQuestionType.Text,
            AnswerType = CardAnswerType.Text,
            CardCollectionId = Guid.Empty   
        };

        protected void GoBack() => NavigationManager.NavigateTo("/");

        protected void AddCard(CardCreateModel card)
        {
            card = card with { CardCollectionId = Collection.Id };

            Cards.Add(card);

            // Reset form
            NewCard = new CardCreateModel
            {
                QuestionType = CardQuestionType.Text,
                AnswerType = CardAnswerType.Text,
                CardCollectionId = Guid.Empty  
            };
        }

        protected void DeleteCard(CardCreateModel card)
        {
            Cards.Remove(card);
        }

        protected void EditCard(CardCreateModel card)
        {
            var cardUpdate = new CardUpdateModel
            {
                Id = Guid.NewGuid(), // Mocked
                CardCollectionId = Collection.Id,
                QuestionType = card.QuestionType,
                AnswerType = card.AnswerType,
                QuestionText = card.QuestionText,
                QuestionImageUrl = card.QuestionImageUrl,
                CorrectAnswerText = card.CorrectAnswerText,
                Description = card.Description
            };

            NavigationManager.NavigateTo(
                $"/collections/{CollectionId}/cards/{cardUpdate.Id}/edit"
            );
        }
    }
}
