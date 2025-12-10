using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

public class CardCollectionListBase : ComponentBase
{
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected ICollection<CardCollectionListModel> Collections { get; set; } = new List<CardCollectionListModel>();
    protected CardCollectionFilter Filter { get; set; } = new CardCollectionFilter();

    protected override async Task OnInitializedAsync()
    {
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

    protected async Task ApplyFiltersAsync()
    {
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

    protected void Play(Guid collectionId)
    {
        NavigationManager.NavigateTo($"collections/{collectionId}/play");
    }

    protected void ShowCards(Guid collectionId)
    {
        NavigationManager.NavigateTo($"collections/{collectionId}");
    }

    protected void CreateCardCollection()
    {
        NavigationManager.NavigateTo($"collections/create");
    }
}