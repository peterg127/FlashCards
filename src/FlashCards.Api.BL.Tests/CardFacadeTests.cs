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
        var creatorId = Guid.NewGuid();
        var userRoles = new List<string>();

        var entity = new CardEntity
        {
            Id = itemId,
            QuestionType = CardQuestionType.Text,
            AnswerType = CardAnswerType.Text,
            CardCollectionId = Guid.NewGuid(),
            CreatorId = creatorId
        };

        repositoryMock.Setup(r => r.GetByIdAsync(itemId)).ReturnsAsync(entity);
        repositoryMock.Setup(r => r.DeleteAsync(itemId)).Returns(Task.CompletedTask);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(true);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        await facade.DeleteAsync(itemId, creatorId, userRoles);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(itemId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenEntityDoesNotExist()
    {
        // Arrange
        var repositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);
        var itemId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var userRoles = new List<string>();

        repositoryMock.Setup(r => r.GetByIdAsync(itemId)).ReturnsAsync((CardEntity?)null);
        repositoryMock.Setup(r => r.ExistsAsync(itemId)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        await facade.DeleteAsync(itemId, creatorId, userRoles);

        //Assert
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CallsInsertAndReturnsDetailModel()
    {
        //Arrange
        var repositoryMock = new Mock<ICardRepository>(MockBehavior.Strict);
        var creatorId = Guid.NewGuid();

        var createModel = new CardCreateModel
        {
            CardCollectionId = Guid.NewGuid(),
            AnswerType = CardAnswerType.Text,
            QuestionType = CardQuestionType.Text,
        };
        var entity = createModel.MapToEntity(creatorId);

        repositoryMock.Setup(r => r.InsertAsync(It.IsAny<CardEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        //Act
        var result = await facade.CreateAsync(createModel, creatorId);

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

        var entity = new CardEntity
        {
            Id = updateModel.Id,
            CardCollectionId = updateModel.CardCollectionId,
            AnswerType = updateModel.AnswerType,
            QuestionType = updateModel.QuestionType,
            CreatorId = Guid.NewGuid(),
        };

        repositoryMock.Setup(r => r.GetByIdAsync(updateModel.Id)).ReturnsAsync(entity);
        repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<CardEntity>())).ReturnsAsync(entity);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        var creatorId = entity.CreatorId;
        var userRoles = new List<string>();

        //Act
        var result = await facade.UpdateAsync(updateModel, creatorId, userRoles);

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

        repositoryMock.Setup(r => r.GetByIdAsync(updateModel.Id)).ReturnsAsync((CardEntity?)null);
        repositoryMock.Setup(r => r.ExistsAsync(updateModel.Id)).ReturnsAsync(false);

        var repository = repositoryMock.Object;
        var facade = new CardFacade(repository);

        var creatorId = Guid.NewGuid();
        var userRoles = new List<string>();

        //Act
        var result = await facade.UpdateAsync(updateModel, creatorId, userRoles);

        //Assert
        Assert.Null(result);
        repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<CardEntity>()), Times.Never);
    }
}
