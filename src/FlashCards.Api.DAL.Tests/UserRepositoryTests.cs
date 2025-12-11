using System.Data;
using FlashCards.Api.DAL.Entities;
using FlashCards.Common.Objects.FilterObjects;
using Microsoft.EntityFrameworkCore;

namespace FlashCards.Api.DAL.Tests;

public class UserRepositoryTests : IClassFixture<InMemoryDatabaseFixture>
{
    private readonly InMemoryDatabaseFixture dbFixture;

    public UserRepositoryTests(InMemoryDatabaseFixture dbFixture)
    {
        this.dbFixture = dbFixture;
        dbFixture.InitializeAsync().GetAwaiter().GetResult();
    }

    [Fact]
    public async Task GetById_Return_Requested_User()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act
        var user = await userRepository.GetByIdAsync(dbFixture.UserGuids[0]);

        //Assert
        Assert.NotNull(user);
        Assert.Equal(dbFixture.UserGuids[0], user.Id);
        Assert.Equal("Jack", user.GivenName);
        Assert.Equal("Black", user.Surname);
        Assert.Equal("Teacher", user.Role);
    }

    [Fact]
    public async Task GetById_NonExistingUser()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act
        var user = await userRepository.GetByIdAsync(Guid.NewGuid());

        //Assert
        Assert.Null(user);
    }

    [Fact]
    public async Task InsertAsync_NewUser()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var user = new UserEntity
        {
            Id = Guid.Parse("5E121981-1C6B-49B1-8952-CA2708D226ED"),
            GivenName = "Tester",
            Surname = "Tester",
            Role = "Test user",
            CreatorId = Guid.Parse("5E121981-1C6B-49B1-8952-CA2708D226ED"),
        };

        //Act
        await userRepository.InsertAsync(user);

        //Assert
        var addedUser = await userRepository.GetByIdAsync(user.Id);
        Assert.NotNull(addedUser);
        Assert.Equal(user.Id, addedUser.Id);
    }

    [Fact]
    public async Task InsertAsync_NullEntity()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await userRepository.InsertAsync(null!);
        });
    }

    [Fact]
    public async Task InsertAsync_UserWithExistingId()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        var duplicateUser = new UserEntity
        {
            Id = dbFixture.UserGuids[0],
            GivenName = "Jack",
            Surname = "Black",
            Role = "Teacher",
            CreatorId = dbFixture.UserGuids[0]
        };

        //Assert & Act
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await userRepository.InsertAsync(duplicateUser);
        });
    }

    [Fact]
    public async Task UpdateAsync_ExistingUser()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var updatedUser = new UserEntity
        {
            Id = dbFixture.UserGuids[0],
            GivenName = "Jack",
            Surname = "Black",
            Role = "Updated",
            CreatorId= dbFixture.UserGuids[0]
        };

        //Act
        await userRepository.UpdateAsync(updatedUser);

        //Assert
        var resultUser = await userRepository.GetByIdAsync(dbFixture.UserGuids[0]);
        Assert.NotNull(resultUser);
        Assert.Equal(updatedUser.Role, resultUser.Role);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingUser()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var updatedUser = new UserEntity
        {
            Id = Guid.NewGuid(),
            GivenName = "Jack",
            Surname = "Black",
            Role = "Updated",
            CreatorId = Guid.NewGuid(),
        };

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await userRepository.UpdateAsync(updatedUser);
        });
    }

    [Fact]
    public async Task DeleteAsync_ExistingUserWithCollection()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var collectionRepository = dbFixture.GetCardCollectionRepository();

        //Act
        await userRepository.DeleteAsync(dbFixture.UserGuids[0]);

        //Assert
        var deletedUser = await userRepository.GetByIdAsync(dbFixture.UserGuids[0]);
        Assert.Null(deletedUser);
        var deletedCollection = await collectionRepository.GetByIdAsync(dbFixture.CardCollectionGuids[0]);
        Assert.Null(deletedCollection);
        deletedCollection = await collectionRepository.GetByIdAsync(dbFixture.CardCollectionGuids[1]);
        Assert.Null(deletedCollection);
    }

    [Fact]
    public async Task DeleteAsync_ExistingUserWithLecture()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var lectureRepository = dbFixture.GetLectureRepository();

        //Act 
        await userRepository.DeleteAsync(dbFixture.UserGuids[1]);

        //Assert
        var deletedUser = await userRepository.GetByIdAsync(dbFixture.UserGuids[1]);
        Assert.Null(deletedUser);
        var deletedLecture = await lectureRepository.GetByIdAsync(dbFixture.LectureGuids[0]);
        Assert.Null(deletedLecture);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingUser()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        {
            await userRepository.DeleteAsync(Guid.NewGuid());
        });
    }

    [Fact]
    public async Task ExistsAsync_ExistingUser()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act
        var exists = await userRepository.ExistsAsync(dbFixture.UserGuids[0]);

        //Assert
        Assert.True(exists);
    }

    [Fact]
    public async Task ExistsAsync_NonExistingUser()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act
        var exists = await userRepository.ExistsAsync(Guid.NewGuid());

        //Assert
        Assert.True(!exists);
    }

    [Fact]
    public Task Search_ReturnOnlyMatching()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act
        var results = userRepository.SearchQuery(i => i.Role.Contains("Teacher"));

        //Assert
        Assert.NotEmpty(results);
        Assert.All(results, i => Assert.Contains("Teacher", i.Role));
        return Task.CompletedTask;
    }

    [Fact]
    public Task Search_NoMatch()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();

        //Act
        var results = userRepository.SearchQuery(i => i.Role.Contains("Admin"));

        //Assert
        Assert.Empty(results);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Query_WithTrackingFalse_DoesNotPersist()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var user = await userRepository.GetByIdAsync(dbFixture.UserGuids[0]);

        //Act
        var untrackedUser = await userRepository.Query(tracking: false)
            .FirstAsync(i => i.Id == user!.Id);
        untrackedUser.Role = "No persist";
        await dbFixture.DbContext.SaveChangesAsync();

        //Assert
        var nonUpdatedUser = await userRepository.GetByIdAsync(user!.Id);
        Assert.NotEqual("No persist", nonUpdatedUser!.Role);
    }

    [Fact]
    public async Task Query_WithTrackingTrue_Persists()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var user = await userRepository.GetByIdAsync(dbFixture.UserGuids[0]);

        //Act
        var trackedUser = await userRepository.Query(tracking: true)
            .FirstAsync(i => i.Id == user!.Id);
        trackedUser.Role = "Persist";
        await dbFixture.DbContext.SaveChangesAsync();

        //Assert
        var updatedUser = await userRepository.GetByIdAsync(user!.Id);
        Assert.Equal("Persist", updatedUser!.Role);
    }

    [Fact]
    public async Task GetUserFilteredQuery_WithAttendedLectures_WithoutCreatedCollections()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var filter = new UserFilter { WithAttendedLectures = true, WithCreatedCollections = false };

        //Act
        var users = await userRepository.GetUsersFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(users, i => Assert.NotNull(i.AttendedLectures));
        Assert.All(users, i => Assert.Empty(i.CreatedCollections));
    }

    [Fact]
    public async Task GetUserFilteredQuery_WithCreatedCollections_WithoutAttendedLectures()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var filter = new UserFilter { WithCreatedCollections = true, WithAttendedLectures = false };

        //Act
        var users = await userRepository.GetUsersFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(users, i => Assert.NotNull(i.CreatedCollections));
        Assert.All(users, i => Assert.Empty(i.AttendedLectures));
    }

    [Fact]
    public async Task GetUsersFilteredQuery_WithRoleEquals()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var filter = new UserFilter { RoleEquals = "Teacher" };

        //Act
        var users = await userRepository.GetUsersFilteredQuery(filter).ToListAsync();

        //Assert
        Assert.All(users, i => Assert.Equal("Teacher", i.Role));
    }

    [Fact]
    public async Task GetUsersFilteredQuery_DefaultSorting_SortsByGivenNameAscending()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var filter = new UserFilter { Ascending = true };

        //Act
        var users = await userRepository.GetUsersFilteredQuery(filter).ToListAsync();

        //Assert
        var sorted = users.OrderBy(i => i.GivenName)
            .ThenBy(i => i.Surname)
            .ThenBy(i => i.Id)
            .ToList();
        Assert.Equal(sorted.Select(i => i.Id), users.Select(i => i.Id));
    }

    [Fact]
    public async Task GetUsersFilteredQuery_WithSortField_RoleDescending()
    {
        //Arrange
        var userRepository = dbFixture.GetUserRepository();
        var filter = new UserFilter { SortFields = new() { "role" }, Ascending = false };

        //Act
        var users = await userRepository.GetUsersFilteredQuery(filter).ToListAsync();

        //Assert
        var sorted = users.OrderByDescending(i => i.Role).ThenBy(i => i.Id).ToList();
        Assert.Equal(sorted.Select(i => i.Id), users.Select(i => i.Id));
    }
}
