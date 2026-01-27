using FlashCards.Common.Objects.Models.User;
using FlashCards.Web.BL;
using FlashCards.Web.BL.Clients;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.JSInterop;

public class UserDetailBase : ComponentBase
{
    [Parameter] public Guid Id { get; set; }

    [Inject] protected UserFacade UserFacade { get; set; } = null!;
    [Inject] protected IIdentityUserClient IdentityUserClient { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected IJSRuntime JSRuntime { get; set; } = null!;

    protected UserDetailModel? User {  get; set; }
    protected string? SearchQuery { get; set; }
    protected string? ErrorMessage { get; set; }
    protected bool IsDeleting { get; set; } = false;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            User = await UserFacade.GetByIdAsync(Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading user: {ex.Message}");
        }
    }

    protected async Task DeleteUser()
    {
        if (!await ConfirmDelete())
            return;
        try
        {
            IsDeleting = true;
            ErrorMessage = null;

            // Delete from API first
            await UserFacade.DeleteAsync(Id);
            
            // Then delete from identity
            await IdentityUserClient.DeleteUserAsync(Id);
            
            NavigationManager.NavigateTo("/users");
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (ApiException ex) when (ex.StatusCode == 403)
        {
            ErrorMessage = "Only admin can delete users.";
            IsDeleting = false;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to delete user: {ex.Message}";
            IsDeleting = false;
        }
    }

    private async Task<bool> ConfirmDelete()
    {
        return await JSRuntime.InvokeAsync<bool>("confirm", "Are you sure you want to delete this user? This action cannot be undone and will also remove the user from the identity system.");
    }
}
