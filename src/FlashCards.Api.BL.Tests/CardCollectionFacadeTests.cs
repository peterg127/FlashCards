using System.Linq.Expressions;
using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Entities.Interfaces;
using FlashCards.Api.DAL.Mappers;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.CardCollection;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FlashCards.Api.BL.Tests;

public class CardCollectionFacadeTests
{
    [Fact]
    public async Task DeleteAsync_CallsDelete_WhenEntityExists()
    {
        // Arrange
        var cardCollectionRepositoryMock = new Mock<ICardCollectionRepository>(MockBehavior.Strict);
        var cardRepositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var userRoles = new List<string>();

        var entity = new CardCollectionEntity
        {
            Id = itemId,
            Title = "",
            CardsStartTime = DateTime.Now,
            CardsEndTime = DateTime.Now,
            CreatorId = creatorId
        };

        cardCollectionRepositoryMock.Setup(r => r.GetByIdAsync(itemId)).ReturnsAsync(entity);
        cardCollectionRepositoryMock.Setup(r => r.DeleteAsync(itemId)).Returns(Task.CompletedTask);
        cardCollectionRepositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(true);

        var cardCollectionRepository = cardCollectionRepositoryMock.Object;
        var cardRepository = cardRepositoryMock.Object;
        var facade = new CardCollectionFacade(cardCollectionRepository, cardRepository);

        //Act
        var result = await facade.DeleteAsync(itemId, creatorId, userRoles);

        //Assert
        Assert.True(result);
        cardCollectionRepositoryMock.Verify(r => r.DeleteAsync(itemId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenEntityDoesNotExist()
    {
        // Arrange
        var repositoryMock = new Mock<ICardCollectionRepository>(MockBehavior.Strict);
        var cardRepositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);

        var itemId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var userRoles = new List<string>();

        repositoryMock.Setup(r => r.GetByIdAsync(itemId)).ReturnsAsync((CardCollectionEntity?)null);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var cardRepository = cardRepositoryMock.Object;

        var facade = new CardCollectionFacade(repository, cardRepository);

        //Act
        var result = await facade.DeleteAsync(itemId, creatorId, userRoles);

        //Assert
        Assert.False(result);
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CallsInsertAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<ICardCollectionRepository>(MockBehavior.Strict);
        var cardRepositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);
        var creatorId = Guid.NewGuid();

        var createModel = new CardCollectionCreateModel
        {
            
            CardsEndTime = DateTime.UtcNow.AddDays(7),
            CardsStartTime = DateTime.UtcNow,
            Title = "Title",
        };
        var entity = createModel.MapToEntity(creatorId);

        repositoryMock.Setup(r => r.InsertAsync(It.IsAny<CardCollectionEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var cardRepository = cardRepositoryMock.Object;

        var facade = new CardCollectionFacade(repository, cardRepository);

        //Act
        var result = await facade.CreateAsync(createModel, creatorId);

        //Assert
        repositoryMock.Verify(r => r.InsertAsync(It.Is<CardCollectionEntity>(
            e => e.CreatorId == entity.CreatorId)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CardExists_CallsUpdateAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<ICardCollectionRepository>(MockBehavior.Strict);
        var cardRepositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);


        var updateModel = new CardCollectionUpdateModel
        {
            Id = Guid.NewGuid(),
            CreatorId = Guid.NewGuid(),
            CardsEndTime = DateTime.UtcNow,
            CardsStartTime = DateTime.UtcNow,
            Title = "Title",
        };

        var entity = new CardCollectionEntity
        {
            Id = updateModel.Id,
            Title = updateModel.Title,
            CardsStartTime = updateModel.CardsStartTime,
            CardsEndTime = updateModel.CardsEndTime,
            Description = updateModel.Description,
            CreatorId = updateModel.CreatorId,
        };


        repositoryMock.Setup(r => r.GetByIdAsync(updateModel.Id)).ReturnsAsync(entity);
        repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<CardCollectionEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var cardRepository = cardRepositoryMock.Object;

        var facade = new CardCollectionFacade(repository, cardRepository);

        var creatorId = updateModel.CreatorId;
        var userRoles = new List<string>();

        //Act
        var result = await facade.UpdateAsync(updateModel, creatorId, userRoles);

        //Assert
        repositoryMock.Verify(r => r.UpdateAsync(It.Is<CardCollectionEntity>(
            e => e.Id == updateModel.Id && e.Title == updateModel.Title)), Times.Once);

        Assert.NotNull(result);
        Assert.Equal(updateModel.Id, result!.Id);
        Assert.Equal(updateModel.Title, result.Title);

    }

    [Fact]
    public async Task UpdateAsync_CardDoesNotExist_ReturnsNull()
    {
        //Arrange
        var repositoryMock = new Mock<ICardCollectionRepository>(MockBehavior.Strict);
        var cardRepositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);


        var updateModel = new CardCollectionUpdateModel
        {
            Id = Guid.NewGuid(),
            CreatorId = Guid.NewGuid(),
            CardsEndTime = DateTime.UtcNow,
            CardsStartTime = DateTime.UtcNow,
            Title = "Title",
        };

        repositoryMock.Setup(r => r.GetByIdAsync(updateModel.Id)).ReturnsAsync((CardCollectionEntity?)null);

        var repository = repositoryMock.Object;
        var cardRepository = cardRepositoryMock.Object;

        var facade = new CardCollectionFacade(repository, cardRepository);

        var creatorId = updateModel.CreatorId;
        var userRoles = new List<string>();

        //Act
        var result = await facade.UpdateAsync(updateModel, creatorId, userRoles);

        //Assert
        Assert.Null(result);
        repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<CardCollectionEntity>()), Times.Never);
    }

    [Fact]
    public async Task FindByTitleAsync_ReturnsCollectionsMatchingTitle()
    {
        //Arrange
        var dbContext = CreateInMemoryDatabase();

        var cardRepository = new CardRepository(dbContext, new CardEntityMapper());
        var repository = new CardCollectionRepository(dbContext, new CardCollectionEntityMapper(), cardRepository);

        var facade = new CardCollectionFacade(repository, cardRepository);

        //Act
        var result = await facade.FindByTitleAsync("Math");

        //Assert
        Assert.Single(result);
        Assert.Equal("Math Basics", result[0].Title);
    }
    
    [Fact]
    public async Task FindByCreatorNameAsync_ReturnsCollectionsMatchingTitle()
    {
        //Arrange
        var dbContext = CreateInMemoryDatabase();

        var cardRepository = new CardRepository(dbContext, new CardEntityMapper());
        var repository = new CardCollectionRepository(dbContext, new CardCollectionEntityMapper(), cardRepository);


        var facade = new CardCollectionFacade(repository, cardRepository);

        //Act
        var result = await facade.FindByCreatorNameAsync("Jack");

        //Assert
        Assert.Single(result);
        Assert.Equal("Math Basics", result[0].Title);
    }

    private static FlashCardsDbContext CreateInMemoryDatabase()
    {
        var options = new DbContextOptionsBuilder<FlashCardsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dbContext = new FlashCardsDbContext(options);

        dbContext.CardCollection.AddRange(
            new CardCollectionEntity
            {
                Id = Guid.Parse("beac4442-bac7-4ef3-adea-be5f5c458b07"),
                Title = "Math Basics",
                CardsStartTime = DateTime.UtcNow.AddDays(-30),
                CardsEndTime = DateTime.UtcNow.AddDays(7),
                Description = "Simple arithmetic and number sense",
                CreatorId = Guid.Parse("04c2cac7-3b78-48e4-8c3c-a0287477d64f"),
            },
            new CardCollectionEntity
            {
                Id = Guid.Parse("ac92213f-c8b6-4b6e-b91c-932f033c7b57"),
                Title = "Science Facts",
                CardsStartTime = DateTime.UtcNow.AddDays(1),
                CardsEndTime = DateTime.UtcNow.AddDays(4),
                Description = "Basic science trivia",
                CreatorId = Guid.Parse("49783723-78fe-4a7a-a42a-1a624d41313a"),
            });

        dbContext.Users.AddRange(
            new UserEntity
            {
                Id = Guid.Parse("04c2cac7-3b78-48e4-8c3c-a0287477d64f"),
                GivenName = "Jack",
                Surname = "Black",
                Role = "Teacher",
                CreatorId = Guid.Parse("04c2cac7-3b78-48e4-8c3c-a0287477d64f")
            },
            new UserEntity
            {
                Id = Guid.Parse("49783723-78fe-4a7a-a42a-1a624d41313a"),
                GivenName = "Adam",
                Surname = "White",
                Role = "Student",
                CreatorId = Guid.Parse("49783723-78fe-4a7a-a42a-1a624d41313a")
            });
        dbContext.SaveChanges();

        return dbContext;
    }
}
