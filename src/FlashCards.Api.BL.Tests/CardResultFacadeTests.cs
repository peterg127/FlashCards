using FlashCards.Api.BL.Facades;
using FlashCards.Api.DAL.Repositories.Interfaces;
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
        await facade.DeleteAsync(itemId, TODO, TODO);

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
        await facade.DeleteAsync(itemId, TODO, TODO);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }
}
