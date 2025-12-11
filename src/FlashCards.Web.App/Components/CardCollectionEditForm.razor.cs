using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Components;

public class CardCollectionEditFormBase : ComponentBase
{
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    [Parameter] public CardCollectionUpdateModel Model { get; set; } = null!;
    [Parameter] public EventCallback OnCancel { get; set; }

    protected string? ErrorMessage { get; set; }

    protected async Task HandleValidSubmit()
    {
        try
        {
            var updated = await CardCollectionFacade.UpdateAsync(Model);
            NavigationManager.NavigateTo($"/collections/{updated.Id}");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to save collection: {ex.Message}";
        }
    }

    protected async Task Cancel()
    {
        ErrorMessage = null;
        NavigationManager.NavigateTo($"/collections/{Model.Id}");

        await OnCancel.InvokeAsync();
    }
}