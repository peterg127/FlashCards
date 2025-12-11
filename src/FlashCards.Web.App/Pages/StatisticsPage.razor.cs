using FlashCards.Common.Objects.Models;
using Microsoft.AspNetCore.Components;

public class StatisticsBase : ComponentBase
{
    protected StatisticsModel Statistics { get; set; } = null!;

    protected override async Task OnInitializedAsync()
    {
        Statistics = new StatisticsModel
        {
            UserId = Guid.NewGuid(),
            AverageLectureDurationSeconds = 160,
            Id = Guid.NewGuid(),
            TotalLecturesCount = 10,
            TotalCardsReviewedCount = 200,
        };
    }
}
