using FlashCards.IdentityProvider.DAL.Entities;

namespace FlashCards.IdentityProvider.DAL.Repositories;

public interface IAppUserRepository
{
    Task<IList<AppUserEntity>> SearchAsync(string searchString);
}