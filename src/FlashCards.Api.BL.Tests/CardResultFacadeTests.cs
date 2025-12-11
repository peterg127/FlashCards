using FlashCards.Api.BL.Facades;
using FlashCards.Api.DAL.Entities;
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
        var creatorId = Guid.NewGuid();
        var userRoles = new List<string>();

        var entityy = new CardResultEntity
        {
            Id = itemId,
            CardId = Guid.Empty,
            LectureId = Guid.Empty,
            CreatorId = creatorId
        };

        repositoryMock.Setup(r => r.GetByIdAsync(itemId)).ReturnsAsync(entityy);
        repositoryMock.Setup(r => r.DeleteAsync(itemId)).Returns(Task.CompletedTask);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(true);

        var repository = repositoryMock.Object;
        var facade = new CardResultFacade(repository);

        //Act
        await facade.DeleteAsync(itemId, creatorId, userRoles);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(itemId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenEntityDoesNotExist()
    {
        // Arrange
        var repositoryMock = new Mock<ICardResultRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var userRoles = new List<string>();

        repositoryMock.Setup(r => r.GetByIdAsync(itemId)).ReturnsAsync((CardResultEntity?)null);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var facade = new CardResultFacade(repository);

        //Act
        await facade.DeleteAsync(itemId, creatorId, userRoles);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }
}
