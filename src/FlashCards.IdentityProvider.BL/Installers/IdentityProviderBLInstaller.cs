using FlashCards.Common.Installers;
using FlashCards.IdentityProvider.BL.Facades;
using FlashCards.IdentityProvider.BL.Mappers;
using Microsoft.Extensions.DependencyInjection;

namespace FlashCards.IdentityProvider.BL.Installers;

public class IdentityProviderBLInstaller : IInstaller
{
    public void Install(IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<AppUserClaimMapper>();
        serviceCollection.AddSingleton<AppUserMapper>();

        serviceCollection.AddScoped<IAppUserClaimsFacade, AppUserClaimsFacade>();
        serviceCollection.AddScoped<IAppUserFacade, AppUserFacade>();
    }
}