//using System.Net.Http.Json;
//using FlashCards.Common.Objects.Models.Card;

//namespace FlashCards.Api.EndToEndTests;

//public class CardControllerTests : IAsyncDisposable
//{
//    private readonly FlashCardsApiApplicationFactory _application;
//    private readonly Lazy<HttpClient> _client;

//    public CardControllerTests()
//    {
//        _application = new FlashCardsApiApplicationFactory();
//        _client = new Lazy<HttpClient>(_application.CreateClient());
//    }

//    [Fact]
//    public async Task GetAllCards()
//    {
//        var response = await _client.Value.GetAsync("/api/cards");

//        response.EnsureSuccessStatusCode();

//        var cards = await response.Content.ReadFromJsonAsync<ICollection<CardListModel>>();
//        Assert.NotNull(cards);
//        Assert.NotEmpty(cards);
//    }

//    [Fact]
//    public async Task GetCardById_ReturnsCard_WhenExists()
//    {
//        var existingCardId = Guid.Parse("49783723-78FE-4A7A-A42A-1A624D41313A");
//        var response = await _client.Value.GetAsync($"/api/cards/{existingCardId}");

//        response.EnsureSuccessStatusCode();

//        var card = await response.Content.ReadFromJsonAsync<CardDetailModel>();
//        Assert.NotNull(card);
//        Assert.Equal(existingCardId, card.Id);
//    }

//    [Fact]
//    public async Task GetCardById_ReturnsNotFound_WhenCardDoesNotExist()
//    {
//        var nonExistentCardId = Guid.NewGuid();
//        var response = await _client.Value.GetAsync($"/api/cards/{nonExistentCardId}");

//        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
//    }

//    public async ValueTask DisposeAsync()
//    {
//        await _application.DisposeAsync();
//    }
//}