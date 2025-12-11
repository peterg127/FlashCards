using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Components
{
    public class CardCreateFormBase : ComponentBase
    {
        [Parameter] public CardCreateModel Model { get; set; } = null!;
        [Parameter] public EventCallback<CardCreateModel> OnSubmit { get; set; }

        protected async Task Submit()
        {
            if (Model.QuestionType == CardQuestionType.Text &&
                string.IsNullOrWhiteSpace(Model.QuestionText))
                return;

            if (Model.QuestionType == CardQuestionType.Image &&
                string.IsNullOrWhiteSpace(Model.QuestionImageUrl))
                return;

            await OnSubmit.InvokeAsync(Model);
        }
    }
}