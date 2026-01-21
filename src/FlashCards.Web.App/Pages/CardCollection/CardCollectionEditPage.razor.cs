using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.CardCollection
{
    public class CardCollectionEditPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
        [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;

        protected CardCollectionUpdateModel? Collection { get; set; }
        protected string? ErrorMessage { get; set; }
        protected bool IsSubmitting { get; set; } = false;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Load the collection from API
                var detail = await CardCollectionFacade.GetByIdAsync(CollectionId);

                if (detail is null)
                {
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
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load collection: {ex.Message}";
            }
        }

        protected async Task HandleValidSubmit()
        {
            if (Collection is null)
                return;

            try
            {
                IsSubmitting = true;
                ErrorMessage = null;

                // Update via API
                await CardCollectionFacade.UpdateAsync(Collection);

                // Navigate back to collection detail
                NavigationManager.NavigateTo($"/collections/{CollectionId}");
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save collection: {ex.Message}";
            }
            finally
            {
                IsSubmitting = false;
            }
        }

        protected void Cancel()
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}");
        }
    }
}
