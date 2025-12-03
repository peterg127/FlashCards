using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

public class ShowCardsBase : ComponentBase
{
    [Parameter] public Guid CollectionId { get; set; }

    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected CardFacade CardFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionDetailModel? Collection { get; set; }
    protected ICollection<CardListModel> Cards { get; set; } = new List<CardListModel>();

    protected override async Task OnInitializedAsync()
    {
        await LoadCollectionAsync();
    }

    private async Task LoadCollectionAsync()
    {
        Collection = await CardCollectionFacade.GetByIdAsync(CollectionId);

        if (Collection != null)
        {
            Cards = Collection.Cards?.ToList() ?? new List<CardListModel>();
        }
    }

    protected void CreateCard()
    {
        NavigationManager.NavigateTo($"/collection/{CollectionId}/cards/create");
    }

    protected void EditCard(Guid cardId)
    {
        NavigationManager.NavigateTo($"/collection/{CollectionId}/cards/edit/{cardId}");
    }

    protected async Task DeleteCard(Guid cardId)
    {
        await CardFacade.DeleteAsync(cardId);
        await LoadCollectionAsync();
        StateHasChanged();
    }
}