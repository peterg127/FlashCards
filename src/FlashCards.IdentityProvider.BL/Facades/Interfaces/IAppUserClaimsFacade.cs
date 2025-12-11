using FlashCards.IdentityProvider.BL.Models;

namespace FlashCards.IdentityProvider.BL.Facades;

public interface IAppUserClaimsFacade
{
    Task<IEnumerable<AppUserClaimListModel>> GetAppUserClaimsByUserIdAsync(Guid userId);
}