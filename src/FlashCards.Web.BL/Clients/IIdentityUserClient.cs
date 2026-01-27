namespace FlashCards.Web.BL.Clients;

public interface IIdentityUserClient
{
    Task DeleteUserAsync(Guid userId);
}