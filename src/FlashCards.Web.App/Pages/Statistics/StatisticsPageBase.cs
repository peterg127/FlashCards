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

    protected int CalculateScore(LectureDetailModel lecture)
    {
        if (lecture.CardsPage?.Items == null || lecture.CardsPage.Items.Count == 0)
            return 0;

        // Only count cards that are answered as correct (IsCorrect == true)
        return lecture.CardsPage.Items
            .Count(card => card.CardResults?.Any(cr => cr.IsCorrect == true) ?? false);
    }

    protected int CalculatePercentage(LectureDetailModel lecture)
    {
        if (lecture.CardsPage?.Items == null || lecture.CardsPage.Items.Count == 0)
            return 0;

        int totalCards = lecture.CardsPage.Items.Count;
        int correctAnswers = CalculateScore(lecture);

        return totalCards > 0 ? (int)((correctAnswers * 100) / totalCards) : 0;
    }

    // New method to count unanswered cards
    protected int CalculateUnansweredCount(LectureDetailModel lecture)
    {
        if (lecture.CardsPage?.Items == null)
            return 0;

        return lecture.CardsPage.Items
            .Count(card => card.CardResults == null || 
                          card.CardResults.Count == 0 || 
                          card.CardResults.All(cr => cr.IsCorrect == null));
    }

    protected bool HasUnansweredCards(LectureDetailModel lecture)
    {
        return CalculateUnansweredCount(lecture) > 0;
    }

    protected void ContinuePlaying(Guid lectureId)
    {
        // Navigate to play page with resume mode
        NavigationManager.NavigateTo($"/collections/{GetLectureCollectionId(lectureId)}/play?resumeLectureId={lectureId}");
    }

    private Guid GetLectureCollectionId(Guid lectureId)
    {
        var lecture = Statistics?.Lectures?.Items?.FirstOrDefault(l => l.Id == lectureId);
        return lecture?.CardCollectionId ?? Guid.Empty;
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
        // You can implement detailed view if needed
        NavigationManager.NavigateTo($"/lecture/{lectureId}");
    }
}