using Microsoft.AspNetCore.Components;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.CardCollection;

public class CardCollectionCreatePageBase : ComponentBase
{
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;

    protected CardCollectionCreateModel Model { get; set; } = new()
    {
        Title = "",
        Description = "",
        CardsStartTime = DateTime.UtcNow.Date,
        CardsEndTime = DateTime.UtcNow.Date.AddDays(1),
    };

    protected string? ErrorMessage { get; set; }

    protected async Task HandleValidSubmit()
    {
        try
        {
            ErrorMessage = null;
            await CardCollectionFacade.CreateAsync(Model);
            NavigationManager.NavigateTo("/collections");
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to create collection: {ex.Message}";
        }
    }

    protected void Cancel()
    {
        // Reset model
        Model = new()
        {
            Title = "",
            Description = "",
            CardsStartTime = DateTime.UtcNow.Date,
            CardsEndTime = DateTime.UtcNow.Date.AddDays(1),
        };
        ErrorMessage = null;
        NavigationManager.NavigateTo("/");
    }
}