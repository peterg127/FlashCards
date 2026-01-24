using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.Statistics;

public class StatisticsPageBase : ComponentBase
{
    [Inject] protected StatisticsFacade StatisticsFacade { get; set; } = null!;
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected StatisticsModel? Statistics { get; set; }
    protected bool IsLoading { get; set; } = true;
    protected string? ErrorMessage { get; set; }

    private Dictionary<Guid, CardCollectionDetailModel> collectionCache = new();

    protected override async Task OnInitializedAsync()
    {
        try
        {
            Statistics = await StatisticsFacade.GetUserStatisticsAsync();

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
            ex.Redirect();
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

    protected int CalculateScore(LectureListModel lecture)
    {
        // Cannot calculate score from list model (no cards)
        return 0;
    }

    protected int CalculatePercentage(LectureListModel lecture)
    {
        // Cannot calculate percentage from list model (no cards)
        return 0;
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
}