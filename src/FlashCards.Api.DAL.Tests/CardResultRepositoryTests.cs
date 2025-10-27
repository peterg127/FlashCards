using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL.Tests;

public class CardResultRepositoryTests : IClassFixture<InMemoryDatabaseFixture>
{
    private readonly InMemoryDatabaseFixture dbFixture;

    public CardResultRepositoryTests(InMemoryDatabaseFixture dbFixture)
    {
        this.dbFixture = dbFixture;
        dbFixture.InitializeAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public async Task GetById_Return_Requested_CardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        var cardResult = await cardResultRepository.GetByIdAsync(dbFixture.CardResultGuids[0]);

        //Assert
        Assert.NotNull(cardResult);
        Assert.Equal(dbFixture.CardResultGuids[0], cardResult.Id);
        Assert.Equal(dbFixture.CardGuids[0], cardResult.CardId);
        Assert.Equal(dbFixture.UserGuids[1], cardResult.UserId);
        Assert.Equal(dbFixture.LectureGuids[0], cardResult.LectureId);
    }

    [Fact]
    public async Task GetById_NonExistingCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        var cardResult = await cardResultRepository.GetByIdAsync(Guid.NewGuid());

        //Assert
        Assert.Null(cardResult);
    }

    [Fact]
    public async Task InsertAsync_NewCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();
        var cardResult = new CardResultEntity
        {
            Id = Guid.Parse("2D394599-2D8F-48A4-BA81-AB92E113DBE4"),
            CardId = dbFixture.CardGuids[0],
            UserId = dbFixture.UserGuids[1],
            LectureId = dbFixture.LectureGuids[0],
            AnsweredAt = DateTime.UtcNow.AddMinutes(60),
        };

        //Act
        await cardResultRepository.InsertAsync(cardResult);

        //Assert
        var addedCardResult = await cardResultRepository.GetByIdAsync(cardResult.Id);
        Assert.NotNull(addedCardResult);
        Assert.Equal(cardResult.Id, addedCardResult.Id);
    }

    [Fact]
    public async Task InsertAsync_NullEntity()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await cardResultRepository.InsertAsync(null!);
        });
    }

    [Fact]
    public async Task InsertAsync_CardResultWithExistingId()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        var duplicateCardResult = new CardResultEntity
        {
            Id = dbFixture.CardResultGuids[0],
            CardId = dbFixture.CardGuids[0],
            UserId = dbFixture.UserGuids[1],
            LectureId = dbFixture.LectureGuids[0],
            AnsweredAt = DateTime.UtcNow.AddMinutes(60),
        };

        //Assert & Act
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await cardResultRepository.InsertAsync(duplicateCardResult);
        });
    }

    [Fact]
    public async Task UpdateAsync_ExistingCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();
        var updatedCardResult = new CardResultEntity
        {
            Id = dbFixture.CardResultGuids[0],
            CardId = dbFixture.CardGuids[0],
            UserId = dbFixture.UserGuids[0],
            LectureId = dbFixture.LectureGuids[0],
            AnsweredAt = DateTime.UtcNow.AddMinutes(60),
        };

        //Act
        await cardResultRepository.UpdateAsync(updatedCardResult);

        //Assert
        var resultCardResult = await cardResultRepository.GetByIdAsync(dbFixture.CardResultGuids[0]);
        Assert.NotNull(resultCardResult);
        Assert.Equal(updatedCardResult.UserId, resultCardResult.UserId);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();
        var updatedCardResult = new CardResultEntity
        {
            Id = Guid.NewGuid(),
            CardId = dbFixture.CardGuids[0],
            UserId = dbFixture.UserGuids[1],
            LectureId = dbFixture.LectureGuids[0],
            AnsweredAt = DateTime.UtcNow.AddMinutes(60),
        };

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await cardResultRepository.UpdateAsync(updatedCardResult);
        });
    }

    [Fact]
    public async Task DeleteAsync_ExistingCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        await cardResultRepository.DeleteAsync(dbFixture.CardResultGuids[0]);

        //Assert
        var deletedCardResult = await cardResultRepository.GetByIdAsync(dbFixture.CardResultGuids[0]);
        Assert.Null(deletedCardResult);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await cardResultRepository.DeleteAsync(Guid.NewGuid());
        });
    }

    [Fact]
    public async Task ExistsAsync_ExistingCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        var exists = await cardResultRepository.ExistsAsync(dbFixture.CardResultGuids[0]);

        //Assert
        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsAsync_NonExistingCardResult()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        var exists = await cardResultRepository.ExistsAsync(Guid.NewGuid());

        //Assert
        Assert.True(!exists);
    }

    [Fact]
    public Task Search_ReturnOnlyMatching()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        var results =  cardResultRepository.SearchQuery(i => i.UserId == dbFixture.UserGuids[1]);

        //Assert
        Assert.NotEmpty(results);
        Assert.All(results, i => Assert.Equal(dbFixture.UserGuids[1], i.UserId));
        return Task.CompletedTask;
    }

    [Fact]
    public Task Search_NoMatch()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        var results =  cardResultRepository.SearchQuery(i => i.UserId == dbFixture.UserGuids[0]);

        //Assert
        Assert.Empty(results);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task GetCardResultsFilteredQuery_WithUser()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();
        var filter = new CardResultFilter { WithUser = true };

        //Act
        var cards = await cardResultRepository.GetCardResultsFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(cards, i => Assert.NotNull(i.User));
    }

    [Fact]
    public async Task GetCardResultsFilteredQuery_WithLecture()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();
        var filter = new CardResultFilter { WithLecture = true };

        //Act
        var cards = await cardResultRepository.GetCardResultsFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(cards, i => Assert.NotNull(i.Lecture));
    }

    [Fact]
    public async Task GetCardResultsFilteredQuery_WithCard()
    {
        //Arrange
        var cardResultRepository = dbFixture.GetCardResultRepository();
        var filter = new CardResultFilter { WithCard = true };

        //Act
        var cards = await cardResultRepository.GetCardResultsFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(cards, i => Assert.NotNull(i.Card));
    }
}