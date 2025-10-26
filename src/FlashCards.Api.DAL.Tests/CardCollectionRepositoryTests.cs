using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL.Tests;

public class CardCollectionRepositoryTests : IClassFixture<InMemoryDatabaseFixture>
{
    private readonly InMemoryDatabaseFixture dbFixture;

    public CardCollectionRepositoryTests(InMemoryDatabaseFixture dbFixture)
    {
        this.dbFixture = dbFixture;
        dbFixture.InitializeAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public async Task GetById_Return_Requested_CardCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act
        var cardCollection = await cardCollRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);

        //Assert
        Assert.NotNull(cardCollection);
        Assert.Equal(dbFixture.CardCollectionGuids[0], cardCollection.Id);
        Assert.Equal("Math Basics", cardCollection.Title);
        Assert.Equal("Simple arithmetic and number sense", cardCollection.Description);
        Assert.Equal(dbFixture.UserGuids[0], cardCollection.CreatorId);
    }

    [Fact]
    public async Task GetById_NonExistingCardCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act
        var cardCollection = await cardCollRepository.GetByIdAsync(Guid.NewGuid());

        //Assert
        Assert.Null(cardCollection);
    }

    [Fact]
    public async Task InsertAsync_NewCardCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var cardCollection = new CardCollectionEntity
        {
            Id = Guid.Parse("0BB59041-B7AA-4569-8DF2-9578BDEB8C90"),
            Title = "New Collection",
            CardsStartTime = DateTime.UtcNow,
            CardsEndTime = DateTime.UtcNow.AddDays(7),
            Description = "test",
            CreatorId = dbFixture.UserGuids[0]
        };

        //Act
        await cardCollRepository.InsertAsync(cardCollection);

        //Assert
        var addedCollection = await cardCollRepository.GetByIdAsync(cardCollection.Id);
        Assert.NotNull(addedCollection);
        Assert.Equal(cardCollection.Id, addedCollection.Id);
    }

    [Fact]
    public async Task InsertAsync_NullEntity()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await cardCollRepository.InsertAsync(null!);
        });
    }

    [Fact]
    public async Task InsertAsync_CardColletionWithExistingId()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var duplicateCollection = new CardCollectionEntity
        {
            Id = dbFixture.CardCollectionGuids[0],
            Title = "Math Basics",
            CardsStartTime = DateTime.UtcNow,
            CardsEndTime = DateTime.UtcNow.AddDays(7),
            Description = "Simple arithmetic and number sense",
            CreatorId = dbFixture.UserGuids[0]
        };

        //Assert & Act
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await cardCollRepository.InsertAsync(duplicateCollection);
        });
    }

    [Fact]
    public async Task UpdateAsync_ExistingCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var updatedCollection = new CardCollectionEntity
        {
            Id = dbFixture.CardCollectionGuids[0],
            Title = "Math Basics",
            CardsStartTime = DateTime.UtcNow,
            CardsEndTime = DateTime.UtcNow.AddDays(7),
            Description = "Updated",
            CreatorId = dbFixture.UserGuids[0]
        };

        //Act
        await cardCollRepository.UpdateAsync(updatedCollection);

        //Assert
        var resultColletion = await cardCollRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);
        Assert.NotNull(resultColletion);
        Assert.Equal(updatedCollection.Description, resultColletion.Description);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var updatedCollection = new CardCollectionEntity
        {
            Id = Guid.NewGuid(),
            Title = "Math Basics",
            CardsStartTime = DateTime.UtcNow,
            CardsEndTime = DateTime.UtcNow.AddDays(7),
            Description = "Updated",
            CreatorId = dbFixture.UserGuids[0]
        };

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await cardCollRepository.UpdateAsync(updatedCollection);
        });
    }

    [Fact]
    public async Task DeleteAsync_ExistingCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act
        await cardCollRepository.DeleteAsync(dbFixture.CardCollectionGuids[0]);

        //Assert
        var deletedCollection = await cardCollRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);
        Assert.Null(deletedCollection);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await cardCollRepository.DeleteAsync(Guid.NewGuid());
        });
    }

    [Fact]
    public async Task ExistsAsync_ExsitingCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act
        var exists = await cardCollRepository.ExistsAsync(dbFixture.CardCollectionGuids[0]);

        //Assert
        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsAsync_NonExsitingCollection()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act
        var exists = await cardCollRepository.ExistsAsync(Guid.NewGuid());

        //Assert
        Assert.False(exists);
    }

    [Fact]
    public Task Search_ReturnOnlyMathcing()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act
        var results = cardCollRepository.SearchQuery(i => i.Description!.Contains("Simple arithmetic and number sense"));

        //Assert
        Assert.NotEmpty(results);
        Assert.All(results, i => Assert.Contains("Simple arithmetic and number sens", i.Description));
        return Task.CompletedTask;
    }

    [Fact]
    public Task Search_NoMatch()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();

        //Act
        var results = cardCollRepository.SearchQuery(i => i.Description!.Contains("No match"));

        //Assert
        Assert.Empty(results);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Query_WithTrackingFalse_DoesNotPersist()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var collection = await cardCollRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);

        //Act
        var untrackedCollection = await cardCollRepository.Query(tracking: false)
            .FirstAsync(i => i.Id == collection!.Id);
        untrackedCollection.Description = "No persist";
        await dbFixture.DbContext.SaveChangesAsync();

        //Assert
        var nonUpdatedCollection = await cardCollRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);
        Assert.NotEqual("No persist", nonUpdatedCollection!.Description);
    }

    [Fact]
    public async Task Query_WithTrackingtrue_Persists()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var collection = await cardCollRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);

        //Act
        var trackedCollection = await cardCollRepository.Query(tracking: true)
            .FirstAsync(i => i.Id == collection!.Id);
        trackedCollection.Description = "Persisted";
        await dbFixture.DbContext.SaveChangesAsync();

        //Assert
        var uppdatedCollection = await cardCollRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);
        Assert.Equal("Persisted", uppdatedCollection!.Description);
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_WithoutCards()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { WithCards = false, WithCreator = true, WithUsersAttendedLectures = true };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(collections, i => Assert.Empty(i.Cards));
        Assert.All(collections, i => Assert.NotNull(i.Creator));
        Assert.All(collections, i => Assert.True(i.Lectures.Count >= 0));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_WithoutCreator()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { WithCards = true, WithCreator = false, WithUsersAttendedLectures = true };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(collections, i => Assert.True(i.Cards.Count >= 0));
        Assert.All(collections, i => Assert.Null(i.Creator));
        Assert.All(collections, i => Assert.True(i.Lectures.Count >= 0));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_WithoutLectures()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { WithCards = true, WithCreator = true, WithUsersAttendedLectures = false };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(collections, i => Assert.True(i.Cards.Count >= 0));
        Assert.All(collections, i => Assert.NotNull(i.Creator));
        Assert.All(collections, i => Assert.Empty(i.Lectures));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_DefaultSorting_SortsByTitleAscending()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { Ascending = true };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Act
        var sorted = collections.OrderBy(i => i.Title)
            .ThenBy(i => i.Id)
            .ToList();
        Assert.Equal(sorted.Select(i => i.Id), collections.Select(i => i.Id));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_WithSortField_TitleDesceding()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { SortFields = ["Title"], Ascending = false };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Act
        var sorted = collections.OrderByDescending(i => i.Title)
            .ThenBy(i => i.Id)
            .ToList();
        Assert.Equal(sorted.Select(i => i.Id), collections.Select(i => i.Id));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_Pagination_ReturnsCorrectPage()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { Page = 2, PageSize = 1 };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.Single(collections);
        var allCollections = await dbFixture.DbContext.CardCollection
            .OrderBy(i => i.Title)
            .ToListAsync();
        Assert.Equal(allCollections.Skip(1).Take(1).Select(i => i.Id), collections.Select(i => i.Id));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_FilterByDate_ReturnsOnlyRecentCollections()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter
        {
            CardsStartTime = DateTime.UtcNow.AddDays(-10),
            CardsEndTime = DateTime.UtcNow
        };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(collections, i =>
        Assert.InRange(i.CardsStartTime, filter.CardsStartTime!.Value, filter.CardsEndTime!.Value));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_FilterByAvailable_ReturnsOnlyAvailable()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { FilterAvailableCollections = true };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(collections, i =>
        Assert.True(DateTime.UtcNow >= i.CardsStartTime && DateTime.UtcNow <= i.CardsEndTime));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_FilteredByCardQuestionType_ReturnsMatching()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { FilterByCardQuestionType = CardQuestionType.Text, WithCards = true };

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.NotEmpty(collections);
        Assert.All(collections, collection =>
            Assert.Contains(collection.Cards, card => card.QuestionType == CardQuestionType.Text));
    }

    [Fact]
    public async Task GetCardCollectionFilteredQuery_FilteredByCardAnswerType_ReturnsMatching()
    {
        //Arrange
        var cardCollRepository = dbFixture.GetCardCollectionRepository();
        var filter = new CardCollectionFilter { FilterByAnswerType = CardAnswerType.Text , WithCards = true};

        //Act
        var collections = await cardCollRepository.GetCardCollectionFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.NotEmpty(collections);
        Assert.All(collections, collection =>
            Assert.Contains(collection.Cards, card => card.AnswerType == CardAnswerType.Text));
    }
}