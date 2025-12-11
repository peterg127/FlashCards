using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Mappers;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.Models.User;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace FlashCards.Api.BL.Tests;

public class UserFacadeTests
{
    [Fact]
    public async Task DeleteAsync_CallsDelete_WhenEntityExists()
    {
        // Arrange
        var repositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();

        repositoryMock.Setup(r => r.DeleteAsync(itemId)).Returns(Task.CompletedTask);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(true);

        var repository = repositoryMock.Object;
        var facade = new UserFacade(repository);

        //Act
        await facade.DeleteAsync(itemId);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(itemId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenEntityDoesNotExist()
    {
        // Arrange
        var repositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();

        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var facade = new UserFacade(repository);

        //Act
        await facade.DeleteAsync(itemId);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CallsInsertAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        var creatorId = Guid.NewGuid();

        var createModel = new UserCreateModel
        {
            GivenName = "Jack",
            Surname = "Black",
            Role = "Teacher",
        };
        var entity = createModel.MapToEntity(creatorId);

        repositoryMock.Setup(r => r.InsertAsync(It.IsAny<UserEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var facade = new UserFacade(repository);

        //Act
        var result = await facade.CreateAsync(createModel, entity.Id);

        //Assert
        repositoryMock.Verify(r => r.InsertAsync(It.IsAny<UserEntity>()), Times.Once);
        Assert.Equal(entity.Id, result.Id);
    }

    [Fact]
    public async Task UpdateAsync_CardExists_CallsUpdateAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        var userId = Guid.NewGuid();

        var updateModel = new UserUpdateModel
        {
            Id = userId,
            GivenName = "Jack",
            Surname = "Black",
            Role = "Teacher",
        };

        var entity = new UserEntity
        {
            Id = updateModel.Id,
            GivenName = updateModel.GivenName,
            Surname = updateModel.Surname,
            Role = updateModel.Role,
            CreatorId = userId,
        };

        repositoryMock.Setup(r => r.GetByIdAsync(updateModel.Id)).ReturnsAsync(entity);
        repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<UserEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var facade = new UserFacade(repository);

        var creatorId = userId;
        var userRoles = new List<string>();

        //Act
        var result = await facade.UpdateAsync(updateModel, userId);

        //Assert
        repositoryMock.Verify(r => r.UpdateAsync(It.Is<UserEntity>(
            e => e.Id == updateModel.Id)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CardDoesNotExist_ReturnsNull()
    {
        //Arrange
        var repositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        var userId = Guid.NewGuid();

        var updateModel = new UserUpdateModel
        {
            Id = userId,
            GivenName = "Jack",
            Surname = "Black",
            Role = "Teacher",
        };

        repositoryMock.Setup(r => r.GetByIdAsync(updateModel.Id)).ReturnsAsync((UserEntity?)null);

        var repository = repositoryMock.Object;
        var facade = new UserFacade(repository);

        //Act
        var result = await facade.UpdateAsync(updateModel, userId);

        //Assert
        Assert.Null(result);
        repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<UserEntity>()), Times.Never);
    }

    [Fact]
    public async Task SearchByNameAsync_ReturnsMatchingUser()
    {
        //Arrange
        var dbContext = CreateInMemoryDatabase();

        var cardCollectionRepositoryMock = new Mock<ICardCollectionRepository>(MockBehavior.Strict);
        var repository = new UserRepository(dbContext, new UserEntityMapper(), cardCollectionRepositoryMock.Object);
        var facade = new UserFacade(repository);

        //Act
        var result = await facade.SearchByNameAsync("ack");

        //Assert
        Assert.Single(result);
        Assert.Equal("Jack", result[0].GivenName);
    }

    private static FlashCardsDbContext CreateInMemoryDatabase()
    {
        var options = new DbContextOptionsBuilder<FlashCardsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dbContext = new FlashCardsDbContext(options);

        dbContext.Users.AddRange(
            new UserEntity
            {
                Id = Guid.Parse("04c2cac7-3b78-48e4-8c3c-a0287477d64f"),
                GivenName = "Jack",
                Surname = "Black",
                Role = "Teacher",
                CreatorId = Guid.Parse("04c2cac7-3b78-48e4-8c3c-a0287477d64f"),
            },
            new UserEntity
            {
                Id = Guid.Parse("49783723-78fe-4a7a-a42a-1a624d41313a"),
                GivenName = "Adam",
                Surname = "White",
                Role = "Student",
                CreatorId = Guid.Parse("49783723-78fe-4a7a-a42a-1a624d41313a"),
            });
        dbContext.SaveChanges();

        return dbContext;
    }
}
