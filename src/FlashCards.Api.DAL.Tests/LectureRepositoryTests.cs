using FlashCards.Api.DAL.Entities;

namespace FlashCards.Api.DAL.Tests;

public class LectureRepositoryTests : IClassFixture<InMemoryDatabaseFixture>
{
    private readonly InMemoryDatabaseFixture dbFixture;

    public LectureRepositoryTests(InMemoryDatabaseFixture dbFixture)
    {
        this.dbFixture = dbFixture;
        dbFixture.InitializeAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public async Task GetById_Return_Requested_Lecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act
        var lecture = await lectureRepository.GetByIdAsync(dbFixture.LectureGuids[0]);

        //Assert
        Assert.NotNull(lecture);
        Assert.Equal(dbFixture.LectureGuids[0], lecture.Id);
        Assert.True(lecture.IsCompleted);
        Assert.Equal(dbFixture.CardCollectionGuids[0], lecture.CardCollectionId);
        Assert.Equal(dbFixture.UserGuids[1], lecture.CreatorId);
    }

    [Fact]
    public async Task GetById_NonExistingLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act
        var lecture = await lectureRepository.GetByIdAsync(Guid.NewGuid());

        //Assert
        Assert.Null(lecture);
    }

    [Fact]
    public async Task InsertAsync_NewLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();
        var lecture = new LectureEntity
        {
            Id = Guid.Parse("57E275E7-B551-4F7E-B646-B7BB946D4DC3"),
            IsCompleted = false,
            CardCollectionId = dbFixture.CardCollectionGuids[1],
            CreatorId = dbFixture.UserGuids[1],
            StartedAt = DateTimeOffset.UtcNow,
        };

        //Act
        await lectureRepository.InsertAsync(lecture);

        //Assert
        var addedLecture = await lectureRepository.GetByIdAsync(lecture.Id);
        Assert.NotNull(addedLecture);
        Assert.Equal(lecture.Id, addedLecture.Id);
    }

    [Fact]
    public async Task InsertAsync_NullEntity()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await lectureRepository.InsertAsync(null!);
        });
    }

    [Fact]
    public async Task InsertAsync_LectureWithExistingId()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        var duplicateLecture = new LectureEntity
        {
            Id = dbFixture.LectureGuids[0],
            IsCompleted = true,
            CardCollectionId = dbFixture.CardCollectionGuids[0],
            CreatorId = dbFixture.UserGuids[1],
            StartedAt = DateTimeOffset.UtcNow,
        };

        //Assert & Act
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await lectureRepository.InsertAsync(duplicateLecture);
        });
    }

    [Fact]
    public async Task UpdateAsync_ExistingLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();
        var updatedLecture = new LectureEntity
        {
            Id = dbFixture.LectureGuids[0],
            IsCompleted = false,
            CardCollectionId = dbFixture.CardCollectionGuids[0],
            CreatorId = dbFixture.UserGuids[1],
            StartedAt = DateTimeOffset.UtcNow,
        };

        //Act
        await lectureRepository.UpdateAsync(updatedLecture);

        //Assert
        var resultLecture = await lectureRepository.GetByIdAsync(dbFixture.LectureGuids[0]);
        Assert.NotNull(resultLecture);
        Assert.Equal(updatedLecture.IsCompleted, resultLecture.IsCompleted);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();
        var updatedLecture = new LectureEntity
        {
            Id = Guid.NewGuid(),
            IsCompleted = false,
            CardCollectionId = dbFixture.CardCollectionGuids[0],
            CreatorId = dbFixture.UserGuids[1],
            StartedAt = DateTimeOffset.UtcNow,
        };

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await lectureRepository.UpdateAsync(updatedLecture);
        });
    }

    [Fact]
    public async Task DeleteAsync_ExistingLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();
        var cardResultRepository = dbFixture.GetCardResultRepository();
        await cardResultRepository.DeleteAsync(dbFixture.CardResultGuids[0]);
        await cardResultRepository.DeleteAsync(dbFixture.CardResultGuids[1]);
        await cardResultRepository.DeleteAsync(dbFixture.CardResultGuids[2]);

        //Act
        await lectureRepository.DeleteAsync(dbFixture.LectureGuids[0]);

        //Assert
        var deletedLecture = await lectureRepository.GetByIdAsync(dbFixture.LectureGuids[0]);
        Assert.Null(deletedLecture);
    }

    [Fact]
    public async Task DeleteAsync_ExistingLectureWithCardResults()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();
        var cardResultRepository = dbFixture.GetCardResultRepository();

        //Act
        await lectureRepository.DeleteAsync(dbFixture.LectureGuids[0]);

        //Assert
        var deletedLecture = await lectureRepository.GetByIdAsync(dbFixture.LectureGuids[0]);
        Assert.Null(deletedLecture);
        Assert.False((await cardResultRepository.ExistsAsync(dbFixture.CardResultGuids[0])) ||
                     (await cardResultRepository.ExistsAsync(dbFixture.CardResultGuids[1])) ||
                     (await cardResultRepository.ExistsAsync(dbFixture.CardResultGuids[2])));
    }

    [Fact]
    public async Task DeleteAsync_NonExistingLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await lectureRepository.DeleteAsync(Guid.NewGuid());
        });
    }

    [Fact]
    public async Task ExistsAsync_ExistingLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act
        var exists = await lectureRepository.ExistsAsync(dbFixture.LectureGuids[0]);

        //Assert
        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsAsync_NonExistingLecture()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act
        var exists = await lectureRepository.ExistsAsync(Guid.NewGuid());

        //Assert
        Assert.True(!exists);
    }

    [Fact]
    public Task Search_ReturnOnlyMatching()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act
        var results = lectureRepository.SearchQuery(i => i.IsCompleted == true);

        //Assert
        Assert.NotEmpty(results);
        Assert.All(results, i => Assert.True(i.IsCompleted));
        return Task.CompletedTask;
    }

    [Fact]
    public Task Search_NoMatch()
    {
        //Arrange
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act
        var results = lectureRepository.SearchQuery(i => i.IsCompleted == false);

        //Assert
        Assert.Empty(results);
        return Task.CompletedTask;
    }
}
