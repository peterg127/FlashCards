//using System.Net.Http.Json;
//using FlashCards.Common.Objects.Models.CardCollection;

//namespace FlashCards.Api.EndToEndTests;

//public class CardCollectionControllerTests : IAsyncDisposable
//{
//    private readonly FlashCardsApiApplicationFactory _application;
//    private readonly Lazy<HttpClient> _client;

//    public CardCollectionControllerTests()
//    {
//        _application = new FlashCardsApiApplicationFactory();
//        _client = new Lazy<HttpClient>(_application.CreateClient());
//    }

//    [Fact]
//    public async Task GetAllCardCollections()
//    {
//        var response = await _client.Value.GetAsync("/api/cardcollections");

//        response.EnsureSuccessStatusCode();

//        var collections = await response.Content.ReadFromJsonAsync<ICollection<CardCollectionListModel>>();
//        Assert.NotNull(collections);
//        Assert.NotEmpty(collections);
//    }

//    [Fact]
//    public async Task GetCardCollectionById_ReturnsCollection_WhenExists()
//    {
//        var existingCollectionId = Guid.Parse("75459F75-0703-4EF5-A5A0-3483454A9BD8");
//        var response = await _client.Value.GetAsync($"/api/cardcollections/{existingCollectionId}");

//        response.EnsureSuccessStatusCode();

//        var collection = await response.Content.ReadFromJsonAsync<CardCollectionDetailModel>();
//        Assert.NotNull(collection);
//        Assert.Equal(existingCollectionId, collection.Id);
//    }

//    [Fact]
//    public async Task GetCardCollectionById_ReturnsNotFound_WhenCollectionDoesNotExist()
//    {
//        var nonExistentCollectionId = Guid.NewGuid();
//        var response = await _client.Value.GetAsync($"/api/cardcollections/{nonExistentCollectionId}");

//        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
//    }

//    public async ValueTask DisposeAsync()
//    {
//        await _application.DisposeAsync();
//    }
//}