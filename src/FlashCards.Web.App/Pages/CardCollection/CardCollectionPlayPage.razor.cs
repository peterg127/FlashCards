using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

public class CardCollectionPlayBase : ComponentBase
{
    [Parameter] public Guid Id { get; set; }

    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionDetailModel? Collection { get; set; }
    protected CardListModel? CurrentCard { get; set; }
    protected int CurrentIndex { get; set; } = 0;
    protected bool ShowAnswer { get; set; } = false;

    private System.Timers.Timer _timer;
    protected TimeSpan Elapsed { get; set; } = TimeSpan.Zero;
    private DateTime _startTime;

    private readonly List<CardListModel> mockCardList = new()
    {
        new CardListModel
        {
            Id = Guid.NewGuid(),
            QuestionType = CardQuestionType.Text,
            QuestionText = "What is 7 + 5?",
            AnswerType = CardAnswerType.Text,
        },
        new CardListModel
        {
            Id = Guid.NewGuid(),
            QuestionType = CardQuestionType.Text,
            QuestionText = "What is the square root of 81?",
            AnswerType = CardAnswerType.Text,
        },
        new CardListModel
        {
            Id = Guid.NewGuid(),
            QuestionType = CardQuestionType.Text,
            QuestionText = "Solve for x: 2x + 3 = 11",
            AnswerType = CardAnswerType.Text,
        },
        new CardListModel
        {
            Id = Guid.NewGuid(),
            QuestionType = CardQuestionType.Text,
            QuestionText = "What is the derivate of x^2?",
            AnswerType = CardAnswerType.Text,
        }
    };

    private readonly CardCollectionDetailModel mockCollection = new()
    {
        Id = Guid.Parse("FF31299D-C73B-4624-B76A-BA78385996D5"),
        Title = "Math Basics",
        CardsStartTime = DateTime.UtcNow.AddDays(-30),
        CardsEndTime = DateTime.UtcNow.AddDays(7),
        CreatorId = Guid.NewGuid()
    };

    protected override async Task OnInitializedAsync()
    {
        //Collection = await CardCollectionFacade.GetByIdAsync(Id);

        mockCollection.Cards = mockCardList;
        Collection = mockCollection;
        CurrentCard = Collection.Cards.FirstOrDefault();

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

    protected void NextCard()
    {
        ShowAnswer = false;
        CurrentIndex++;

        if(CurrentIndex < Collection.Cards.Count)
        {
            CurrentCard = Collection.Cards[CurrentIndex];
        }
        else
        {
            CurrentCard = null;
            _timer.Stop();
        }
    }

    protected void Back()
    {
        NavigationManager.NavigateTo($"/collections/{Id}");
    }
}