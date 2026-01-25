using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

public class UserListBase : ComponentBase
{
    [Inject] protected UserFacade UserFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    protected ICollection<UserListModel> Users { get; set; } = new List<UserListModel>();
    protected UserFilter Filter { get; set; } = new UserFilter();

    protected string? SearchQuery { get; set; }
    protected bool IsAuthenticated { get; set; }
    protected bool IsLoading { get; set; }
    protected string? ErrorMessage { get; set; }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            IsAuthenticated = authState.User.Identity?.IsAuthenticated ?? false;

            await LoadUsersAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    protected async Task LoadUsersAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            Users = await UserFacade.GetAllAsync(
                page: Filter.Page,
                pageSize: Filter.PageSize,
                ascending: Filter.Ascending,
                roleEquals: Filter.RoleEquals,
                sortFields: Filter.SortFields
             );
        }
        catch (AccessTokenNotAvailableException ex)
        {
            if(IsAuthenticated)
            {
                ex.Redirect();
            }
            else
            {
                ErrorMessage = "Unavle to load users at this time.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load users: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected async Task ApplyFiltersAsync()
    {
        await LoadUsersAsync();
    }

    protected async Task SearchAsync()
    {

    }

    protected void ShowDetail(Guid userId)
    {

    }

    protected void OnSortOrderChanged(ChangeEventArgs e)
    {
        if(bool.TryParse(e.Value?.ToString(), out var isAscending))
        {
            Filter.Ascending = isAscending;
        }
    }
}
