using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Web.BL;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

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
        protected bool IsSubmitting { get; set; } = false;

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
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load card: {ex.Message}";
            }
        }

        protected async Task HandleValidSubmit()
        {
            if (Card is null)
                return;

            try
            {
                // Validation
                if (Card.QuestionType == CardQuestionType.Text && string.IsNullOrWhiteSpace(Card.QuestionText))
                {
                    ErrorMessage = "Question text is required.";
                    return;
                }

                if (Card.QuestionType == CardQuestionType.Image && string.IsNullOrWhiteSpace(Card.QuestionImageUrl))
                {
                    ErrorMessage = "Image URL is required.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(Card.CorrectAnswerText))
                {
                    ErrorMessage = "Correct answer is required.";
                    return;
                }

                IsSubmitting = true;
                ErrorMessage = null;

                // Update card via API
                await CardFacade.UpdateAsync(Card.Id, Card);

                // Navigate back to card management
                NavigationManager.NavigateTo($"/collections/{CollectionId}/cards");
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                ErrorMessage = "Only the creator of the collection or admin can edit cards.";
                IsSubmitting = false;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save card: {ex.Message}";
                IsSubmitting = false;
            }
            finally
            {
                if (IsSubmitting)
                {
                    IsSubmitting = false;
                }
            }
        }

        protected void Cancel()
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}/cards");
        }
    }
}