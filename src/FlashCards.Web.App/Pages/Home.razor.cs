using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System.Security.Claims;

public class HomeBase : ComponentBase
{
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    protected ICollection<CardCollectionListModel> Collections { get; set; } = new List<CardCollectionListModel>();
    protected CardCollectionFilter Filter { get; set; } = new CardCollectionFilter { Page = 1, PageSize = 10 };
    protected string? SearchQuery { get; set; }
    protected string SelectedSortField { get; set; } = "";
    protected bool IsAuthenticated { get; set; }
    protected bool IsLoading { get; set; }
    protected string? ErrorMessage { get; set; }
    protected Guid CurrentUserId { get; set; } = Guid.Empty;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            // Check authentication state and get current user ID
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            IsAuthenticated = authState.User.Identity?.IsAuthenticated ?? false;
            
            if (IsAuthenticated)
            {
                var userIdClaim = authState.User.FindFirst(ClaimTypes.NameIdentifier) 
                    ?? authState.User.FindFirst("sub");
                
                if (userIdClaim?.Value != null && Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    CurrentUserId = userId;
                }
            }

            // Load collections for everyone (authenticated or not)
            await LoadCollectionsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    protected async Task LoadCollectionsAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            Collections = await CardCollectionFacade.GetAllAsync(
                page: Filter.Page,
                pageSize: Filter.PageSize,
                ascending: Filter.Ascending,
                sortFields: Filter.SortFields,
                filterAvailableCollections: Filter.FilterAvailableCollections,
                cardsStartTime: Filter.CardsStartTime,
                cardsEndTime: Filter.CardsEndTime
            );
        }
        catch (AccessTokenNotAvailableException ex)
        {
            // Only redirect if user is authenticated but token is missing
            if (IsAuthenticated)
            {
                ex.Redirect();
            }
            else
            {
                // Unauthenticated users can still view public collections
                ErrorMessage = "Unable to load collections at this time.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load collections: {ex.Message}";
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

        await LoadCollectionsAsync();
        StateHasChanged();
    }

    protected async Task NextPage()
    {
        Filter.Page++;
        await LoadCollectionsAsync();
    }

    protected async Task PreviousPage()
    {
        if (Filter.Page > 1)
        {
            Filter.Page--;
            await LoadCollectionsAsync();
        }
    }

    protected async Task SearchAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            Collections = await CardCollectionFacade.SearchAsync(SearchQuery, null);
        }
        catch (AccessTokenNotAvailableException ex)
        {
            if (IsAuthenticated)
            {
                ex.Redirect();
            }
            else
            {
                ErrorMessage = "Unable to search at this time.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Search failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected void Play(Guid collectionId)
    {
        if (!IsAuthenticated)
        {
            NavigationManager.NavigateTo("authentication/login");
            return;
        }
        NavigationManager.NavigateTo($"collections/{collectionId}/play");
    }

    protected async Task ShowCards(Guid collectionId)
    {
        if (!IsAuthenticated)
        {
            ErrorMessage = "You must be logged in to view collection details. Please sign in.";
            return;
        }

        try
        {
            NavigationManager.NavigateTo($"collections/{collectionId}");
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
    }

    protected void CreateCardCollection()
    {
        if (!IsAuthenticated)
        {
            NavigationManager.NavigateTo("authentication/login");
            return;
        }
        NavigationManager.NavigateTo($"collections/create");
    }

    protected void OnSortOrderChanged(ChangeEventArgs e)
    {
        if (bool.TryParse(e.Value?.ToString(), out var isAscending))
        {
            Filter.Ascending = isAscending;
        }
    }

    protected bool IsUserCollection(CardCollectionListModel collection)
    {
        return IsAuthenticated && CurrentUserId != Guid.Empty && collection.CreatorId == CurrentUserId;
    }
}