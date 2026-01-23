using Microsoft.AspNetCore.Components;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.Card;

public class CardListPageBase : ComponentBase
{
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected CardFacade CardFacade { get; set; } = null!;

    protected ICollection<CardListModel> Cards { get; set; } = new List<CardListModel>();
    protected string? SearchQuery { get; set; }
    protected bool IsLoading { get; set; }
    protected string? ErrorMessage { get; set; }
    protected int CurrentPage { get; set; } = 1;
    protected int PageSize { get; set; } = 12;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            await LoadCardsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load cards: {ex.Message}";
        }
    }

    protected async Task LoadCardsAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            Cards = await CardFacade.GetAllAsync(page: CurrentPage, pageSize: PageSize);
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load cards: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected async Task SearchAsync()
    {
        try
        {
            CurrentPage = 1;
            await LoadCardsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Search failed: {ex.Message}";
        }
    }

    protected void ViewCard(Guid cardId)
    {
        NavigationManager.NavigateTo($"/cards/{cardId}");
    }

    protected void EditCard(Guid cardId)
    {
        NavigationManager.NavigateTo($"/cards/{cardId}/edit");
    }

    protected async Task DeleteCard(Guid cardId)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            await CardFacade.DeleteAsync(cardId);
            await LoadCardsAsync();
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to delete card: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected async Task NextPageAsync()
    {
        CurrentPage++;
        await LoadCardsAsync();
    }

    protected async Task PreviousPageAsync()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            await LoadCardsAsync();
        }
    }
}