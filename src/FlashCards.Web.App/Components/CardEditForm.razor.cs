using Microsoft.AspNetCore.Components;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Enums;

namespace FlashCards.Web.App.Components
{
    public partial class CardEditFormBase : ComponentBase
    {
        [Parameter] public CardUpdateModel Model { get; set; } = null!;
        [Parameter] public EventCallback<CardUpdateModel> OnSubmit { get; set; }
        [Parameter] public EventCallback OnCancel { get; set; }

        protected string? ErrorMessage { get; set; }

        protected async Task HandleValidSubmit()
        {
            // validation
            if (Model.QuestionType == CardQuestionType.Text &&
                string.IsNullOrWhiteSpace(Model.QuestionText))
            {
                ErrorMessage = "Question text is required.";
                return;
            }

            if (Model.QuestionType == CardQuestionType.Image &&
                string.IsNullOrWhiteSpace(Model.QuestionImageUrl))
            {
                ErrorMessage = "Image URL is required.";
                return;
            }

            ErrorMessage = null;
            await OnSubmit.InvokeAsync(Model);
        }

        protected async Task Cancel()
        {
            ErrorMessage = null;
            await OnCancel.InvokeAsync();
        }
    }
}