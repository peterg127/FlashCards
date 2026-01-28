using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.Statistics;

public class StatisticsPageBase : ComponentBase
{
    [Inject] protected StatisticsFacade StatisticsFacade { get; set; } = null!;
    [Inject] protected LectureFacade LectureFacade { get; set; } = null!;
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;
    [Inject] protected AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;

    protected StatisticsModel? Statistics { get; set; }
    protected bool IsLoading { get; set; } = true;
    protected string? ErrorMessage { get; set; }
    protected Guid? DeletingLectureId { get; set; }
    protected bool IsAuthenticated { get; set; }

    // Filter properties
    protected int Page { get; set; } = 1;
    protected int PageSize { get; set; } = 10;
    protected bool Ascending { get; set; } = true;
    protected string SelectedSortField { get; set; } = "";
    protected bool? IsCompletedFilter { get; set; }
    protected DateTimeOffset? SessionDateFilter { get; set; }
    protected string? CollectionTitleFilter { get; set; }

    private Dictionary<Guid, CardCollectionDetailModel> collectionCache = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            IsAuthenticated = authState.User.Identity?.IsAuthenticated ?? false;

            await LoadStatisticsAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            IsLoading = false;
        }
    }

    protected async Task LoadStatisticsAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var sortFields = string.IsNullOrEmpty(SelectedSortField) 
                ? null 
                : new[] { SelectedSortField };

            // Convert single date to a date range (entire day)
            DateTimeOffset? startedAtFrom = null;
            DateTimeOffset? startedAtTo = null;

            if (SessionDateFilter.HasValue)
            {
                startedAtFrom = SessionDateFilter.Value.Date;
                startedAtTo = SessionDateFilter.Value.Date.AddDays(1).AddTicks(-1);
            }

            Statistics = await StatisticsFacade.GetUserStatisticsAsync(
                page: Page,
                pageSize: PageSize,
                ascending: Ascending,
                sortFields: sortFields,
                isCompleted: IsCompletedFilter,
                startedAtFrom: startedAtFrom,
                startedAtTo: startedAtTo,
                cardCollectionTitle: CollectionTitleFilter);

            if (Statistics?.Lectures?.Items != null)
            {
                // Preload collection names
                foreach (var lecture in Statistics.Lectures.Items)
                {
                    if (!collectionCache.ContainsKey(lecture.CardCollectionId))
                    {
                        var collection = await CardCollectionFacade.GetByIdAsync(lecture.CardCollectionId);
                        if (collection != null)
                        {
                            collectionCache[lecture.CardCollectionId] = collection;
                        }
                    }
                }
            }

            IsLoading = false;
        }
        catch (AccessTokenNotAvailableException ex)
        {
            if (IsAuthenticated)
            {
                ex.Redirect();
            }
            else
            {
                ErrorMessage = "You need to be logged in to view statistics. Please log in and try again.";
                IsLoading = false;
            }
        }
        catch (ApiException ex) when (ex.StatusCode == 401)
        {
            ErrorMessage = "You need to be logged in to view statistics. Please log in and try again.";
            IsLoading = false;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading statistics: {ex.Message}";
            IsLoading = false;
        }
    }

    protected string GetCollectionName(Guid collectionId)
    {
        return collectionCache.ContainsKey(collectionId)
            ? collectionCache[collectionId].Title
            : "Loading...";
    }

    protected string GetFormattedDuration(double? seconds)
    {
        if (seconds == null || seconds == 0)
            return "0s";

        var span = TimeSpan.FromSeconds(seconds.Value);
        
        if (span.TotalHours > 0)
            return $"{(int)span.TotalHours}h {span.Minutes}m {span.Seconds}s";
        
        if (span.Minutes > 0)
            return $"{span.Minutes}m {span.Seconds}s";
        
        return $"{span.Seconds}s";
    }

    protected void ViewLectureDetails(Guid lectureId)
    {
        NavigationManager.NavigateTo($"/statistics/{lectureId}");
    }

    protected async Task DeleteLecture(Guid lectureId)
    {
        try
        {
            DeletingLectureId = lectureId;
            await LectureFacade.DeleteLectureAsync(lectureId);

            // Remove the deleted lecture from the list
            if (Statistics?.Lectures?.Items != null)
            {
                var lectureToRemove = Statistics.Lectures.Items.FirstOrDefault(l => l.Id == lectureId);
                if (lectureToRemove != null)
                {
                    Statistics.Lectures.Items.Remove(lectureToRemove);
                    Statistics.TotalLecturesCount--;
                }
            }

            ErrorMessage = null;
            DeletingLectureId = null;
        }
        catch (AccessTokenNotAvailableException ex)
        {
            if (IsAuthenticated)
            {
                ex.Redirect();
            }
            else
            {
                ErrorMessage = "You need to be logged in to delete lectures. Please log in and try again.";
                DeletingLectureId = null;
            }
        }
        catch (ApiException ex) when (ex.StatusCode == 401)
        {
            ErrorMessage = "You need to be logged in to delete lectures. Please log in and try again.";
            DeletingLectureId = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error deleting lecture: {ex.Message}";
            DeletingLectureId = null;
        }
    }

    protected async Task ApplyFiltersAsync()
    {
        Page = 1; // Reset to first page when applying filters
        await LoadStatisticsAsync();
    }

    protected async Task NextPage()
    {
        Page++;
        await LoadStatisticsAsync();
    }

    protected async Task PreviousPage()
    {
        if (Page > 1)
        {
            Page--;
            await LoadStatisticsAsync();
        }
    }

    protected void OnSortOrderChanged(ChangeEventArgs e)
    {
        if (bool.TryParse(e.Value?.ToString(), out var isAscending))
        {
            Ascending = isAscending;
        }
    }

    protected void OnCompletedFilterChanged(ChangeEventArgs e)
    {
        if (e.Value is string strValue)
        {
            if (strValue == "")
                IsCompletedFilter = null;
            else if (bool.TryParse(strValue, out var boolValue))
                IsCompletedFilter = boolValue;
        }
    }
}