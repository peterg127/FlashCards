using FlashCards.Common.Objects.FilterObjects;
using FlashCards.Common.Objects.Models.User;
using FlashCards.Common.Options;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.Extensions.Options;

public class UserListBase : ComponentBase
{
    [Inject] protected UserFacade UserFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;
    [Inject] protected IOptions<IdentityOptions> IdentityOptions { get; set; } = null!;

    protected ICollection<UserListModel> Users { get; set; } = new List<UserListModel>();
    protected UserFilter Filter { get; set; } = new UserFilter { Page = 1, PageSize = 10};

    protected string? SearchQuery { get; set; }

    protected string SelectedSortField { get; set; } = "";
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
                ErrorMessage = "Unable to load users at this time.";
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
        Filter.Page = 1;

        if (!string.IsNullOrEmpty(SelectedSortField))
        {
            Filter.SortFields = new List<string> { SelectedSortField };
        }
        else
        {
            Filter.SortFields = null;
        }
        await LoadUsersAsync();
        StateHasChanged();
    }

    protected async Task NextPage()
    {
        Filter.Page++;
        await LoadUsersAsync();
    }

    protected async Task PreviousPage()
    {
        if(Filter.Page > 1)
        {
            Filter.Page--;
            await LoadUsersAsync();
        }
        
    }

    protected async Task SearchAsync()
    {
        if(string.IsNullOrEmpty(SearchQuery))
        {
            await LoadUsersAsync();
        }
        else
        {
            try
            {
                IsLoading = true;
                ErrorMessage = null;

                Users = await UserFacade.SearchAsync(SearchQuery);
            }
            catch (AccessTokenNotAvailableException ex)
            {
                if (IsAuthenticated)
                {
                    ex.Redirect();
                }
                else
                {
                    ErrorMessage = "Unable to search at this time.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Search failed: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }   
    }

    protected void ShowDetail(Guid userId)
    {
        try
        {
            NavigationManager.NavigateTo($"users/{userId}");
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
    }

    protected void CreateUser()
    {
        var authority = IdentityOptions.Value.Authority;
        NavigationManager.NavigateTo($"{authority}/Account/Create");
    }

    protected void OnSortOrderChanged(ChangeEventArgs e)
    {
        if(bool.TryParse(e.Value?.ToString(), out var isAscending))
        {
            Filter.Ascending = isAscending;
        }
    }
}
