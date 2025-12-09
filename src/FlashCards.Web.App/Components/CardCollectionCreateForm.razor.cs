using Microsoft.AspNetCore.Components;
using FlashCards.Common.Objects.Models.CardCollection;

namespace FlashCards.Web.App.Components;

public class CardCollectionCreateFormBase : ComponentBase
{
    [Parameter]
    public EventCallback<CardCollectionCreateModel> OnSubmit { get; set; }
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionCreateModel Model { get; set; } =
        new CardCollectionCreateModel
        {
            Title = "",
            Description = "",
            CardsStartTime = DateTime.UtcNow.Date,
            CardsEndTime = DateTime.UtcNow.Date.AddDays(1),
            CreatorId = Guid.Empty // will be mocked on submit
        };

    protected string? ErrorMessage { get; set; }

    protected async Task HandleValidSubmit()
    {

        await OnSubmit.InvokeAsync(Model);
    }
    protected void Cancel()
    {
        // Reset model
        Model = new CardCollectionCreateModel
        {
            Title = "",
            Description = "",
            CardsStartTime = DateTime.UtcNow.Date,
            CardsEndTime = DateTime.UtcNow.Date.AddDays(1),
            CreatorId = Guid.Empty
        };
        ErrorMessage = null;
        NavigationManager.NavigateTo("/");
    }
}