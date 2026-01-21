using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Common.Objects.Models.CardResult;
using FlashCards.Common.Objects.Models.Lecture;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

public class CardCollectionPlayBase : ComponentBase
{
    [Parameter] public Guid Id { get; set; }
    [SupplyParameterFromQuery] public Guid? ResumeLectureId { get; set; }

    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected LectureFacade LectureFacade { get; set; } = null!;
    [Inject] protected CardResultFacade CardResultFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionDetailModel? Collection { get; set; }
    protected LectureDetailModel? CurrentLecture { get; set; }
    protected CardDetailModel? CurrentCard { get; set; }
    protected int CurrentIndex { get; set; } = 0;
    protected bool ShowAnswer { get; set; } = false;
    protected bool IsLoading { get; set; } = true;
    protected string? ErrorMessage { get; set; }
    protected bool IsResuming { get; set; } = false;

    private System.Timers.Timer _timer;
    protected TimeSpan Elapsed { get; set; } = TimeSpan.Zero;
    private DateTime _startTime;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            // Load the collection first
            Collection = await CardCollectionFacade.GetByIdAsync(Id);

            if (Collection == null)
            {
                ErrorMessage = "Collection not found.";
                IsLoading = false;
                return;
            }

            // Check if resuming from statistics
            if (ResumeLectureId.HasValue && ResumeLectureId.Value != Guid.Empty)
            {
                IsResuming = true;
                await ResumeLecture();
            }
            else
            {
                await StartNewLecture();
            }

            IsLoading = false;
        }
        catch (AccessTokenNotAvailableException ex)
        {
            ex.Redirect();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading collection: {ex.Message}";
            IsLoading = false;
        }
    }

    private async Task StartNewLecture()
    {
        // Start a lecture session
        CurrentLecture = await LectureFacade.StartLectureAsync(Id);

        if (CurrentLecture?.CardsPage?.Items == null || CurrentLecture.CardsPage.Items.Count == 0)
        {
            ErrorMessage = "No cards available in this collection.";
            return;
        }

        // Get the first card
        CurrentCard = CurrentLecture.CardsPage.Items.FirstOrDefault();
        CurrentIndex = 0;

        StartTimer();
    }

    private async Task ResumeLecture()
    {
        try
        {
            // ✅ Fetch the EXISTING lecture by ID (don't create a new one)
            CurrentLecture = await LectureFacade.GetLectureByIdAsync(ResumeLectureId.Value);

            if (CurrentLecture?.CardsPage?.Items == null || CurrentLecture.CardsPage.Items.Count == 0)
            {
                ErrorMessage = "No cards available in this lecture.";
                return;
            }

            // ✅ Start from the BEGINNING (index 0), not from unanswered cards
            CurrentIndex = 0;
            CurrentCard = CurrentLecture.CardsPage.Items.FirstOrDefault();

            StartTimer();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error resuming lecture: {ex.Message}";
        }
    }

    private void StartTimer()
    {
        _startTime = DateTime.UtcNow;
        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += (_, _) =>
        {
            Elapsed = DateTime.UtcNow - _startTime;
            InvokeAsync(StateHasChanged);
        };
        _timer.Start();
    }

    protected void ToggleCard() => ShowAnswer = !ShowAnswer;

    protected async Task AnswerCard(bool isCorrect)
    {
        if (CurrentLecture == null || CurrentCard == null)
            return;

        try
        {
            // Create CardResult
            var cardResultModel = new CardResultCreateModel
            {
                CardId = CurrentCard.Id,
                LectureId = CurrentLecture.Id,
                AnsweredAt = DateTime.UtcNow,
                IsCorrect = isCorrect
            };

            await CardResultFacade.CreateAsync(cardResultModel);

            // Move to next card
            ShowAnswer = false;
            CurrentIndex++;

            if (CurrentIndex < CurrentLecture.CardsPage?.Items.Count)
            {
                CurrentCard = CurrentLecture.CardsPage.Items[CurrentIndex];
            }
            else
            {
                // All cards completed, end the lecture
                await EndLecture();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error recording answer: {ex.Message}";
        }
    }

    protected async Task EndLecture()
    {
        _timer.Stop();

        try
        {
            if (CurrentLecture != null)
            {
                await LectureFacade.EndLectureAsync(CurrentLecture.Id);
            }

            NavigationManager.NavigateTo($"/collections/{Id}");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error ending lecture: {ex.Message}";
        }
    }

    protected async Task Back()
    {
        _timer.Stop();
        NavigationManager.NavigateTo($"/collections/{Id}");
    }
}