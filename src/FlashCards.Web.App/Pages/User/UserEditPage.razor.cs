using FlashCards.Common.Objects.Models.User;
using FlashCards.Web.BL;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FlashCards.Web.App.Pages.User
{
    public class UserEditPageBase : ComponentBase
    {
        [Parameter] public Guid UserId { get; set; }

        [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
        [Inject] protected UserFacade UserFacade { get; set; } = null!;
        [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;
        [Inject] protected IJSRuntime JS { get; set; } = null!;

        protected UserUpdateModel? User {  get; set; }
        protected string? ErrorMessage { get; set; }
        protected bool IsSubmitting { get; set; } = false;
        protected bool IsUnauthorized { get; set; } = false;
        protected bool IsLoading { get; set; } = true;
        protected Guid CurrentUserId { get; set; } = Guid.Empty;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var userIdClaim = authState.User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? authState.User.FindFirst("sub");

                if (userIdClaim?.Value != null && Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    CurrentUserId = userId;
                }

                var detail = await UserFacade.GetByIdAsync(UserId);

                if (detail is null)
                {
                    NavigationManager.NavigateTo("/");
                    return;
                }

                if (detail.Id != CurrentUserId)
                {
                    IsUnauthorized = true;
                    IsLoading = false;
                    return;
                }

                User = new UserUpdateModel
                {
                    Id = detail.Id,
                    GivenName = detail.GivenName,
                    Surname = detail.Surname,
                    PhotoUrl = detail.PhotoUrl,
                    Role = detail.Role,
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
            if (User is null)
                return;
            try
            {
                IsSubmitting = true;
                ErrorMessage = null;

                await UserFacade.UpdateAsync(User);

                await JS.InvokeVoidAsync("history.back");
            }
            catch (AccessTokenNotAvailableException ex)
            {
                ex.Redirect();
            }
            catch (ApiException ex) when (ex.StatusCode == 403)
            {
                ErrorMessage = "Only the user can edit their profile.";
                IsSubmitting = false;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to save changes: {ex.Message}";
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

        protected async Task Cancel()
        {
            await JS.InvokeVoidAsync("history.back");
        }
    }
}
