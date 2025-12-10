using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Components;

public class CardCollectionEditFormBase : ComponentBase
{
    [Parameter] public CardCollectionUpdateModel Model { get; set; } = null!;
    [Parameter] public EventCallback<CardCollectionUpdateModel> OnSubmit { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    protected string? ErrorMessage { get; set; }

    protected async Task HandleValidSubmit()
    {
        await OnSubmit.InvokeAsync(Model);
    }

    protected async Task Cancel()
    {
        ErrorMessage = null;
        await OnCancel.InvokeAsync();
    }
}