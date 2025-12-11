using System.Threading.Tasks;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

public class CardCollectionDetailBase : ComponentBase
{
    [Parameter] public Guid Id { get; set; }

    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionDetailModel? Collection { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Collection = await CardCollectionFacade.GetByIdAsync(Id);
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
        await CardCollectionFacade.DeleteAsync(Id);
    }
}