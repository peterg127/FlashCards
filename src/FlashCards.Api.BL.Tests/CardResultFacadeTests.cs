using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Common.Objects.Models.CardResult;
using Moq;

namespace FlashCards.Api.BL.Tests;

public class CardResultResultFacadeTests
{
    [Fact]
    public async Task DeleteAsync_CallsDelete_WhenEntityExists()
    {
        // Arrange
        var repositoryMock = new Mock<ICardResultRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();

        repositoryMock.Setup(r => r.DeleteAsync(itemId)).Returns(Task.CompletedTask);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(true);

        var repository = repositoryMock.Object;
        var facade = new CardResultFacade(repository);

        //Act
        await facade.DeleteAsync(itemId);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(itemId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenEntityDoesNotExist()
    {
        // Arrange
        var repositoryMock = new Mock<ICardResultRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();

        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var facade = new CardResultFacade(repository);

        //Act
        await facade.DeleteAsync(itemId);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CallsInsertAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<ICardResultRepository>(MockBehavior.Strict);

        var createModel = new CardResultCreateModel
        {
            CardId = Guid.NewGuid(),
            LectureId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
        };
        var entity = createModel.MapToItemEntity();

        repositoryMock.Setup(r => r.InsertAsync(It.IsAny<CardResultEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var facade = new CardResultFacade(repository);

        //Act
        var result = await facade.CreateAsync(createModel);

        //Assert
        repositoryMock.Verify(r => r.InsertAsync(It.Is<CardResultEntity>(
            e => e.CardId == entity.CardId)), Times.Once);
    }
}
