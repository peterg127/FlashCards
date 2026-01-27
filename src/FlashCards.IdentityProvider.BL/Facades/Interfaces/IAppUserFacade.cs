using FlashCards.Common.Objects.Models.User;
using FlashCards.IdentityProvider.BL.Models;

namespace FlashCards.IdentityProvider.BL.Facades;

public interface IAppUserFacade
{
    Task<Guid?> CreateAppUserAsync(AppUserCreateModel appUserModel);
    Task<bool> ValidateCredentialsAsync(string userName, string password);
    Task<Guid> GetUserIdByUserNameAsync(string userName);
    Task<AppUserDetailModel?> GetUserByIdAsync(Guid id);
    Task<IList<AppUserListModel>> SearchAsync(string searchString);
    Task<AppUserDetailModel?> GetUserByUserNameAsync(string userName);
    Task<AppUserDetailModel?> GetAppUserByExternalProviderAsync(string provider, string providerIdentityKey);
    Task<AppUserDetailModel> CreateExternalAppUserAsync(AppUserExternalCreateModel appUserModel);
    Task<bool> ActivateUserAsync(string securityCode, string email);
    Task<bool> IsEmailConfirmedAsync(string userName);
    Task<bool> DeleteAsync(Guid id);
}