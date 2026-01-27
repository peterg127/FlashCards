namespace FlashCards.Web.BL.Clients;

public class IdentityUserClient(HttpClient httpClient) : IIdentityUserClient
{
    public async Task DeleteUserAsync(Guid userId)
    {
        var response = await httpClient.DeleteAsync($"user/{userId}");
        response.EnsureSuccessStatusCode();
    }
}