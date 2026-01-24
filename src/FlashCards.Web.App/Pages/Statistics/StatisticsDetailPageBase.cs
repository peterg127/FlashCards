using FlashCards.Common.Objects.Models;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace FlashCards.Web.App.Pages.Statistics;

public class StatisticsDetailPageBase : ComponentBase
{
    [Parameter]
    public Guid LectureId { get; set; }

    [Inject] protected StatisticsFacade StatisticsFacade { get; set; } = null!;
    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected StatisticsDetailModel? StatisticsDetail { get; set; }
    protected CardCollectionDetailModel? Collection { get; set; }
    protected bool IsLoading { get; set; } = true;
    protected string? ErrorMessage { get; set; }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            if (LectureId == Guid.Empty)
            {
                ErrorMessage = "Invalid lecture ID.";
                IsLoading = false;
                return;
            }

            StatisticsDetail = await StatisticsFacade.GetLectureStatisticsDetailAsync(LectureId);

            if (StatisticsDetail?.Lecture != null)
            {
                Collection = await CardCollectionFacade.GetByIdAsync(StatisticsDetail.Lecture.CardCollectionId);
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

    protected int CalculateScore(LectureDetailModel lecture)
    {
        if (lecture.CardsPage?.Items == null || lecture.CardsPage.Items.Count == 0)
            return 0;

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

    protected void GoBack()
    {
        NavigationManager.NavigateTo("/statistics");
    }

    protected void PlayAgain()
    {
        if (StatisticsDetail?.Lecture != null)
        {
            NavigationManager.NavigateTo($"/collections/{StatisticsDetail.Lecture.CardCollectionId}/play?resumeLectureId={LectureId}");
        }
    }
}