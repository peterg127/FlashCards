//using System.Net.Http.Json;
//using FlashCards.Common.Objects.Models.User;

//namespace FlashCards.Api.EndToEndTests;

//public class UserControllerTests : IAsyncDisposable
//{
//    private readonly FlashCardsApiApplicationFactory _application;
//    private readonly Lazy<HttpClient> _client;

//    public UserControllerTests()
//    {
//        _application = new FlashCardsApiApplicationFactory();
//        _client = new Lazy<HttpClient>(_application.CreateClient());
//    }

//    [Fact]
//    public async Task GetAllUsers()
//    {
//        var response = await _client.Value.GetAsync("/api/users");

//        response.EnsureSuccessStatusCode();

//        var users = await response.Content.ReadFromJsonAsync<ICollection<UserListModel>>();
//        Assert.NotNull(users);
//        Assert.NotEmpty(users);
//    }
//    [Fact]
//    public async Task GetUserById_ReturnsUser_WhenExists()
//    {
//        var existingUserId = Guid.Parse("5076D826-2CE5-4C74-B613-76165ABBD617"); 
//        var response = await _client.Value.GetAsync($"/api/users/{existingUserId}");

//        response.EnsureSuccessStatusCode();

//        var user = await response.Content.ReadFromJsonAsync<UserDetailModel>();
//        Assert.NotNull(user);
//        Assert.Equal(existingUserId, user.Id);
//    }

//    [Fact]
//    public async Task GetUserById_ReturnsNotFound_WhenUserDoesNotExist()
//    {
//        var nonExistentUserId = Guid.NewGuid();
//        var response = await _client.Value.GetAsync($"/api/users/{nonExistentUserId}");

//        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
//    }


//    public async ValueTask DisposeAsync()
//    {
//        await _application.DisposeAsync();
//    }
//}