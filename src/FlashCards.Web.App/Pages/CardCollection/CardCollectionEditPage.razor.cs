using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

namespace FlashCards.Web.App.Pages.CardCollection
{
    public class CardCollectionEditPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
        [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;

        protected CardCollectionUpdateModel? Collection { get; set; }
        protected string? ErrorMessage { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Load the real collection from API
                var detail = await CardCollectionFacade.GetByIdAsync(CollectionId);

                if (detail is null)
                {
                    // Redirect or show error if not found
                    NavigationManager.NavigateTo("/collections");
                    return;
                }

                // Map API detail model to update model
                Collection = new CardCollectionUpdateModel
                {
                    Id = detail.Id,
                    Title = detail.Title,
                    Description = detail.Description,
                    CardsStartTime = detail.CardsStartTime,
                    CardsEndTime = detail.CardsEndTime,
                    CreatorId = detail.Creator?.Id ?? Guid.Empty
                };
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load collection: {ex.Message}";
            }
        }

        protected async Task HandleSubmit(CardCollectionUpdateModel updatedCollection)
        {
            if (Collection is null)
                return;

            try
            {
                // Call facade to update via API
                await CardCollectionFacade.UpdateAsync(updatedCollection);

                // Navigate back to detail page after successful update
                NavigationManager.NavigateTo($"/collections/{CollectionId}");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save collection: {ex.Message}";
            }
        }

        protected void HandleCancel()
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}");
        }
    }
}
