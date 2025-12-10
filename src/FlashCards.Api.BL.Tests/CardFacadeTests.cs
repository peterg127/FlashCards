using FlashCards.Api.BL.Facades;
using FlashCards.Api.BL.Mappers;
using FlashCards.Api.DAL.Entities;
using FlashCards.Api.DAL.Entities.Interfaces;
using FlashCards.Api.DAL.Mappers;
using FlashCards.Api.DAL.Repositories;
using FlashCards.Api.DAL.Repositories.Interfaces;
using FlashCards.Api.DAL.Tests;
using FlashCards.Common.Enums;
using FlashCards.Common.Objects.Models.Card;
using Microsoft.EntityFrameworkCore.InMemory.Storage.Internal;
using Moq;

namespace FlashCards.Api.BL.Tests;

public class CardFacadeTests
{

    [Fact]
    public async Task DeleteAsync_CallsDelete_WhenEntityExists()
    {
        // Arrange
        var repositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();

        repositoryMock.Setup(r => r.DeleteAsync(itemId)).Returns(Task.CompletedTask);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(true);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        await facade.DeleteAsync(itemId, TODO, TODO);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(itemId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenEntityDoesNotExist()
    {
        // Arrange
        var repositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();

        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        await facade.DeleteAsync(itemId, TODO, TODO);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CallsInsertAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);

        var createModel = new CardCreateModel
        {
            CardCollectionId = Guid.NewGuid(),
            AnswerType = CardAnswerType.Text,
            QuestionType = CardQuestionType.Text,
        };
        var entity = createModel.MapToEntity();

        repositoryMock.Setup(r => r.InsertAsync(It.IsAny<CardEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        var result = await facade.CreateAsync(createModel, TODO);

        //Assert
        repositoryMock.Verify(r => r.InsertAsync(It.Is<CardEntity>(
            e => e.CardCollectionId == entity.CardCollectionId)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CardExists_CallsUpdateAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);

        var updateModel = new CardUpdateModel
        {
            Id = Guid.NewGuid(),
            CardCollectionId = Guid.NewGuid(),
            AnswerType = CardAnswerType.Text,
            QuestionType = CardQuestionType.Text,
        };
        var entity = updateModel.MapToEntity();

        repositoryMock.Setup(r => r.ExistsAsync(updateModel.Id)).ReturnsAsync(true);
        repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<CardEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        var result = await facade.UpdateAsync(updateModel, TODO, TODO);

        //Assert
        repositoryMock.Verify(r => r.UpdateAsync(It.Is<CardEntity>(
            e => e.Id == updateModel.Id)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CardDoesNotExist_ReturnsNull()
    {
        //Arrange
        var repositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);

        var updateModel = new CardUpdateModel
        {
            Id = Guid.NewGuid(),
            CardCollectionId = Guid.NewGuid(),
            AnswerType = CardAnswerType.Text,
            QuestionType = CardQuestionType.Text,
        };
        var entity = updateModel.MapToEntity();

        repositoryMock.Setup(r => r.ExistsAsync(updateModel.Id)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        var result = await facade.UpdateAsync(updateModel, TODO, TODO);

        //Assert
        Assert.Null(result);
        repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<CardEntity>()), Times.Never);
    }
}
