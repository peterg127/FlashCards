using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Components;

public class CardCollectionEditPageBase : ComponentBase
{
    [Parameter] public Guid CollectionId { get; set; }

    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionUpdateModel? Collection { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Collection = new()
        {
            Id = CollectionId,
            Title = "Example",
            CardsStartTime = DateTime.UtcNow,
            CardsEndTime = DateTime.UtcNow,
            CreatorId = Guid.Empty,
            Description = "Sample description"
        };

        await Task.CompletedTask;
    }

    protected async Task HandleSubmit(CardCollectionUpdateModel updatedCollection)
    {
        // Mock "saving"
        Console.WriteLine($"Saving collection: {updatedCollection.Title}");

        // await CardCollectionFacade.UpdateAsync(updatedCard);

        NavigationManager.NavigateTo($"/collections/{CollectionId}");

        await Task.CompletedTask;
    }

    protected void HandleCancel()
    {
        NavigationManager.NavigateTo($"/collections/{CollectionId}");
    }
}
