using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using FlashCards.Common.Objects.Models.CardCollection;
using FlashCards.Web.BL.Facades;
using Microsoft.AspNetCore.Components;

public class CardCollectionDetailBase : ComponentBase
{
    [Parameter] public Guid Id { get; set; }

    [Inject] protected CardCollectionFacade CardCollectionFacade { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected CardCollectionDetailModel? Collection { get; set; }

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
        Description = "Simple arithmetic and number sense",
        CreatorId = Guid.Parse("69E6186D-ED4F-492C-8AD4-235C09824177"),
        Creator = new()
        {
            Id = Guid.Parse("69E6186D-ED4F-492C-8AD4-235C09824177"),
            GivenName = "Jack",
            Surname = "Black"
        }
    };

    protected override async Task OnInitializedAsync()
    {
        //Collection = await CardCollectionFacade.GetByIdAsync();

        Collection = mockCollection;
        Collection.Cards = mockCardList;
    }

    protected void CreateCard()
    {
        NavigationManager.NavigateTo($"/collection/{Id}/cards/create");
    }

    protected void EditCard(Guid cardId)
    {
        NavigationManager.NavigateTo($"/collection/{Id}/cards/edit/{cardId}");
    }

    protected async Task DeleteCard(Guid cardId)
    {
        
        StateHasChanged();
    }

    protected void Play(Guid collectionId)
    {
        NavigationManager.NavigateTo($"collections/{collectionId}/play");
    }
}