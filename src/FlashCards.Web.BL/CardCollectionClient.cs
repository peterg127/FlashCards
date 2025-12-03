namespace FlashCards.Web.BL;

public partial class CardCollectionClient
{
    public CardCollectionClient(HttpClient httpClient, string baseUrl)
        : this(httpClient)
    {
        BaseUrl = baseUrl;
    }
}