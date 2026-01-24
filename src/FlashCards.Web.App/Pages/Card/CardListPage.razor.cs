using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.Card;

public class CardListPageBase : ComponentBase
{
    [Parameter] public Guid CollectionId { get; set; }

    [Inject] protected CardFacade CardFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected ICollection<CardListModel> Cards { get; set; } = new List<CardListModel>();
    protected CardFilter Filter { get; set; } = new CardFilter { Page = 1, PageSize = 10 };
    protected string? SearchQuery { get; set; }
    protected string? DescriptionQuery { get; set; }
    protected string SelectedSortField { get; set; } = "";
    protected bool IsLoading { get; set; }
    protected string? ErrorMessage { get; set; }
    protected Guid? DeletingCardId { get; set; }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            Filter.CardCollectionId = CollectionId;
            await LoadCardsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    protected async Task LoadCardsAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            Cards = await CardFacade.GetAllAsync(
                page: Filter.Page,
                pageSize: Filter.PageSize,
                ascending: Filter.Ascending,
                sortFields: Filter.SortFields,
                questionTitle: SearchQuery,
                description: DescriptionQuery,
                cardCollectionId: CollectionId);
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

    protected async Task ApplyFiltersAsync()
    {
        Filter.Page = 1; // Reset to first page when applying filters

        // Update sort fields based on selected field
        if (!string.IsNullOrEmpty(SelectedSortField))
        {
            Filter.SortFields = new List<string> { SelectedSortField };
        }
        else
        {
            Filter.SortFields = null;
        }

        await LoadCardsAsync();
        StateHasChanged();
    }

    protected async Task NextPage()
    {
        Filter.Page++;
        await LoadCardsAsync();
    }

    protected async Task PreviousPage()
    {
        if (Filter.Page > 1)
        {
            Filter.Page--;
            await LoadCardsAsync();
        }
    }

    protected void OnSortOrderChanged(ChangeEventArgs e)
    {
        if (bool.TryParse(e.Value?.ToString(), out var isAscending))
        {
            Filter.Ascending = isAscending;
        }
    }

    protected void EditCard(Guid cardId)
    {
        NavigationManager.NavigateTo($"/collections/{CollectionId}/cards/{cardId}/edit");
    }

    protected void ViewCard(Guid cardId)
    {
        NavigationManager.NavigateTo($"/collections/{CollectionId}/cards/{cardId}");
    }

    protected async Task DeleteCard(Guid cardId)
    {
        try
        {
            DeletingCardId = cardId;
            await CardFacade.DeleteAsync(cardId);

            // Remove from list
            var cardToRemove = Cards.FirstOrDefault(c => c.Id == cardId);
            if (cardToRemove != null)
            {
                Cards.Remove(cardToRemove);
            }

            ErrorMessage = null;
            DeletingCardId = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error deleting card: {ex.Message}";
            DeletingCardId = null;
        }
    }

    protected void CreateCard()
    {
        NavigationManager.NavigateTo($"/collections/{CollectionId}/cards/create");
    }

    protected void GoBack()
    {
        NavigationManager.NavigateTo($"/collections/{CollectionId}");
    }
}