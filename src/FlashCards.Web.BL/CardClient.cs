namespace FlashCards.Web.BL;

public partial class CardClient
{
    public CardClient(HttpClient httpClient, string baseUrl)
        : this(httpClient)
    {
        BaseUrl = baseUrl;
    }
}