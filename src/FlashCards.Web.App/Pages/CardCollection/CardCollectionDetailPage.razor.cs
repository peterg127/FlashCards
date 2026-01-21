using System.Threading.Tasks;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

public class CardCollectionDetailBase : ComponentBase
{
    [Parameter] public Guid Id { get; set; }

    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionDetailModel? Collection { get; set; }
    protected string? SearchQuery { get; set; }
    protected bool IsDeleting { get; set; } = false;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            Collection = await CardCollectionFacade.GetByIdAsync(Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading collection: {ex.Message}");
        }
    }

    /// <summary>
    /// Filters cards based on search query (searches in question text and answer text)
    /// </summary>
    protected IEnumerable<CardListModel> FilteredCards
    {
        get
        {
            if (Collection?.Cards == null)
                return [];

            if (string.IsNullOrWhiteSpace(SearchQuery))
                return Collection.Cards;

            var query = SearchQuery.ToLower();
            return Collection.Cards.Where(c =>
                (c.QuestionText?.ToLower().Contains(query) ?? false)
            ).ToList();
        }
    }

    protected void OnSearchInputChange()
    {
        // Trigger re-render when search changes
        StateHasChanged();
    }

    protected void EditCardCollection()
    {
        NavigationManager.NavigateTo($"/collections/{Id}/edit");
    }

    protected void ManageCards()
    {
        NavigationManager.NavigateTo($"/collections/{Id}/cards");
    }

    protected void Play(Guid collectionId)
    {
        NavigationManager.NavigateTo($"collections/{collectionId}/play");
    }

    protected async Task DeleteCard()
    {
        //if (!await ConfirmDelete())
            return;

        try
        {
            IsDeleting = true;
            await CardCollectionFacade.DeleteAsync(Id);
            NavigationManager.NavigateTo("/collections");
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting collection: {ex.Message}");
        }
        finally
        {
            IsDeleting = false;
        }
    }

    //private Task<bool> ConfirmDelete()
    //{
    //    return Task<true>;
    //}
}