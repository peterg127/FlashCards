using FlashCards.Common.Objects.Models.Card;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.Card;

public class CardDetailPageStandaloneBase : ComponentBase
{
    [Parameter] public Guid CardId { get; set; }

    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected CardFacade CardFacade { get; set; } = null!;

    protected CardDetailModel? Card { get; set; }
    protected string? ErrorMessage { get; set; }
    protected bool IsLoading { get; set; }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            IsLoading = true;
            Card = await CardFacade.GetByIdAsync(CardId);

            if (Card is null)
            {
                NavigationManager.NavigateTo("/cards");
                return;
            }
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load card: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected void GoBack()
    {
        NavigationManager.NavigateTo("/cards");
    }

    protected void EditCard()
    {
        NavigationManager.NavigateTo($"/cards/{CardId}/edit");
    }
}