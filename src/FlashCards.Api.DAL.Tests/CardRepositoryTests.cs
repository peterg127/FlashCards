using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL.Tests;

public class CardRepositoryTests : IClassFixture<InMemoryDatabaseFixture>
{
    private readonly InMemoryDatabaseFixture dbFixture;
    public CardRepositoryTests(InMemoryDatabaseFixture dbFixture)
    {
        this.dbFixture = dbFixture;
        dbFixture.InitializeAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public async Task GetById_Return_Requested_Card()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act
        var card = await cardRepository.GetByIdAsync(dbFixture.CardGuids[0]);

        //Assert
        Assert.NotNull(card);
        Assert.Equal(dbFixture.CardGuids[0], card.Id);
        Assert.Equal(CardQuestionType.Text, card.QuestionType);
        Assert.Equal("What is 7 + 5?", card.QuestionText);
        Assert.Equal(CardAnswerType.Text, card.AnswerType);
        Assert.Equal("12", card.CorrectAnswerText);
        Assert.Equal("Basic Addition", card.Description);
        Assert.Equal(dbFixture.CardCollectionGuids[0], card.CardCollectionId);
        Assert.NotNull(card.CardCollection);
        Assert.NotEmpty(card.CardResults);
    }

    [Fact]
    public async Task GetById_NonExistingCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act
        var card = await cardRepository.GetByIdAsync(Guid.NewGuid());

        //Assert
        Assert.Null(card);
    }

    [Fact]
    public async Task InsertAsync_NewCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var card = new CardEntity
        {
            Id = Guid.Parse("F76BB64E-52E5-4CE6-8935-8B1FB64D8C49"),
            QuestionType = CardQuestionType.Text,
            QuestionText = "What is the closest planet to the Sun?",
            AnswerType = CardAnswerType.Text,
            CorrectAnswerText = "The Mercury",
            Description = "Basic astronomy",
            CardCollectionId = dbFixture.CardCollectionGuids[1],
            CreatorId = dbFixture.UserGuids[0]
        };

        //Act
        await cardRepository.InsertAsync(card);

        //Assert
        var addedCard = await cardRepository.GetByIdAsync(card.Id);
        Assert.NotNull(addedCard);
        Assert.Equal(card.Id, addedCard.Id);
        Assert.Equal(card.CorrectAnswerText, addedCard.CorrectAnswerText);
        Assert.NotNull(addedCard.CardCollection);
    }

    [Fact]
    public async Task InsertAsync_NullEntity()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await cardRepository.InsertAsync(null!);
        });
    }

    [Fact]
    public async Task InsertAsync_CardWithExistingId()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        var duplicateCard = new CardEntity
        {
            Id = dbFixture.CardGuids[0],
            QuestionType = CardQuestionType.Text,
            QuestionText = "Duplicate ID",
            AnswerType = CardAnswerType.Text,
            CorrectAnswerText = "12",
            Description = "Should fail",
            CardCollectionId = dbFixture.CardCollectionGuids[0],
            CreatorId = dbFixture.UserGuids[0],
        };

        //Assert & Act
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await cardRepository.InsertAsync(duplicateCard);
        });
    }

    [Fact]
    public async Task UpdateAsync_ExistingCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var updatedCard = new CardEntity
        {
            Id = dbFixture.CardGuids[2],
            QuestionType = CardQuestionType.Text,
            QuestionText = "Solve for x: 3x - 2 = 10",
            AnswerType = CardAnswerType.Text,
            CorrectAnswerText = "4",
            Description = "Updated algebra question",
            CardCollectionId = dbFixture.CardCollectionGuids[0],
            CreatorId = dbFixture.UserGuids[0]

        };

        //Act
        await cardRepository.UpdateAsync(updatedCard);

        //Assert
        var resultCard = await cardRepository.GetByIdAsync(dbFixture.CardGuids[2]);
        Assert.NotNull(resultCard);
        Assert.Equal(updatedCard.Description, resultCard.Description);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var updatedCard = new CardEntity
        {
            Id = Guid.NewGuid(),
            QuestionType = CardQuestionType.Text,
            QuestionText = "Solve for x: 3x - 2 = 10",
            AnswerType = CardAnswerType.Text,
            CorrectAnswerText = "4",
            Description = "Updated algebra question",
            CardCollectionId = dbFixture.CardCollectionGuids[0],
            CreatorId = dbFixture.UserGuids[0]
        };

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await cardRepository.UpdateAsync(updatedCard);
        });
    }

    [Fact]
    public async Task DeleteAsync_ExistingCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        
        //Act
        await cardRepository.DeleteAsync(dbFixture.CardGuids[0]);

        //Assert
        var deletedCard = await cardRepository.GetByIdAsync(dbFixture.CardGuids[0]);
        Assert.Null(deletedCard);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await cardRepository.DeleteAsync(Guid.NewGuid());
        });
    }

    [Fact]
    public async Task ExistsAsync_ExistingCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act
        var exists = await cardRepository.ExistsAsync(dbFixture.CardGuids[0]);

        //Assert
        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsAsync_NonExistingCard()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act
        var exists = await cardRepository.ExistsAsync(Guid.NewGuid());

        //Assert
        Assert.True(!exists);
    }

    [Fact]
    public Task Search_ReturnOnlyMatching()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act
        var results = cardRepository.SearchQuery(i => i.Description!.Contains("Basic"));

        //Assert
        Assert.NotEmpty(results);
        Assert.All(results, i => Assert.Contains("Basic", i.Description));
        return Task.CompletedTask;
    }

    [Fact]
    public Task Search_NoMatch()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();

        //Act
        var results = cardRepository.SearchQuery(i => i.Description!.Contains("Update"));

        //Assert
        Assert.Empty(results);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Query_WithTrackingFalse_DoesNotPersist()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var card = await cardRepository.GetByIdAsync(dbFixture.CardGuids[0]);

        //Act
        var untrackedCard = await cardRepository.Query(tracking: false)
            .FirstAsync(i => i.Id == card!.Id);
        untrackedCard.Description = "No persist";
        await dbFixture.DbContext.SaveChangesAsync();

        //Assert
        var nonUpdatedCard = await cardRepository.GetByIdAsync(card!.Id);
        Assert.NotEqual("No persist", nonUpdatedCard!.Description);
    }

    [Fact]
    public async Task Query_WithTrackingTrue_Persists()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var card = await cardRepository.GetByIdAsync(dbFixture.CardGuids[0]);

        //Act
        var trackedCard = await cardRepository.Query(tracking: true)
            .FirstAsync(i => i.Id == card!.Id);
        trackedCard.Description = "Persisted";
        await dbFixture.DbContext.SaveChangesAsync();

        //Assert
        var updatedCard = await cardRepository.GetByIdAsync(card!.Id);
        Assert.Equal("Persisted", updatedCard!.Description);
    }

    [Fact]
    public async Task GetCardsFilteredQuery_WithCardResults_LoadsResults()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var filter = new CardFilter { WithCardResult = true, WithCardCollections = false };

        //Act
        var cards= await cardRepository.GetCardsFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(cards, i => Assert.NotNull(i.CardResults));
        Assert.All(cards, i => Assert.True(i.CardResults.Count >= 0));
    }

    [Fact]
    public async Task GetCardsFilteredQuery_WithCardCollections_LoadsCollections()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var filter = new CardFilter { WithCardCollections = true, WithCardResult = false};

        //Act
        var cards = await cardRepository.GetCardsFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(cards, i => Assert.NotNull(i.CardCollection));
    }

    [Fact]
    public async Task GetCardsFilteredQuery_NoFlags_NoIncludes()
    {
        //Arrange
        var cardRepository = dbFixture.GetCardRepository();
        var filter = new CardFilter { WithCardCollections = false, WithCardResult = false };

        //Act
        var cards = await cardRepository.GetCardsFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(cards, i => Assert.Null(i.CardCollection));
        Assert.All(cards, i => Assert.Empty(i.CardResults));
    }
}
