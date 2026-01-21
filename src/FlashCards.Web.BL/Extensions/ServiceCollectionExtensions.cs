using FlashCards.Common.Options;
using FlashCards.Web.BL.Installers;
using Microsoft.Extensions.DependencyInjection;

namespace FlashCards.Web.BL.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddInstaller<TInstaller>(
            this IServiceCollection serviceCollection, IdentityOptions identityOptions, string baseUrl)
            where TInstaller : WebBLInstaller, new()
        {
            var installer = new TInstaller();
            installer.Install(serviceCollection, identityOptions, baseUrl);
        }
    }
}