using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using System.Security.Claims;
using FlashCards.Web.BL;

namespace FlashCards.Web.App.Pages.CardCollection
{
    public class CardCollectionEditPageBase : ComponentBase
    {
        [Parameter] public Guid CollectionId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
        [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
        [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

        protected CardCollectionUpdateModel? Collection { get; set; }
        protected string? ErrorMessage { get; set; }
        protected bool IsSubmitting { get; set; } = false;
        protected bool IsUnauthorized { get; set; } = false;
        protected bool IsLoading { get; set; } = true;
        protected Guid CurrentUserId { get; set; } = Guid.Empty;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Get current user ID and roles
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var userIdClaim = authState.User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? authState.User.FindFirst("sub");

                if (userIdClaim?.Value != null && Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    CurrentUserId = userId;
                }

                // Load the collection from API
                var detail = await CardCollectionFacade.GetByIdAsync(CollectionId);

                if (detail is null)
                {
                    NavigationManager.NavigateTo("/collections");
                    return;
                }

                // Check if current user is the creator or admin
                var isAdmin = authState.User.IsInRole("admin");
                if (detail.CreatorId != CurrentUserId && !isAdmin)
                {
                    IsUnauthorized = true;
                    IsLoading = false;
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
                    CreatorId = detail.CreatorId
                };

                IsLoading = false;
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load collection: {ex.Message}";
                IsLoading = false;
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
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                ErrorMessage = "Only the creator of this collection or admin can edit it.";
                IsSubmitting = false;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save collection: {ex.Message}";
                IsSubmitting = false;
            }
            finally
            {
                if (IsSubmitting)
                {
                    IsSubmitting = false;
                }
            }
        }

        protected void Cancel()
        {
            NavigationManager.NavigateTo($"/collections/{CollectionId}");
        }
        protected void GoBack()
        {
            NavigationManager.NavigateTo("/collections");
        }
    }
}
